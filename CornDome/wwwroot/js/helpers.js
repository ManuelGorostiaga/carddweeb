function datasetToCard(dataset) {
    return {
        cardImage: dataset.cardImage,
        cardType: dataset.cardType,
        landscape: dataset.landscape,
        name: dataset.name,
        ability: dataset.ability,
        cost: dataset.cost,
        attack: dataset.attack,
        defense: dataset.defense,
        set: dataset.set || "",
        banlist: dataset.banlist || "0",
        id: dataset.id
    };
}

function createBanlistBadgeHtml(banlistStatus, sizeClass = "") {
    const status = String(banlistStatus ?? "0");
    const modifier = sizeClass ? ` ${sizeClass}` : "";
    if (status === BanlistStatus.Banned) {
        return `<span class="banlist-badge banlist-badge--banned${modifier}" title="Banned" aria-label="Banned"></span>`;
    }
    if (status === BanlistStatus.Limited) {
        return `<span class="banlist-badge banlist-badge--limited${modifier}" title="Restricted to 1 per deck" aria-label="Restricted to 1 per deck">1</span>`;
    }
    if (status === BanlistStatus.Confusing) {
        return `<span class="banlist-badge banlist-badge--confusing${modifier}" title="Confusing" aria-label="Confusing">?</span>`;
    }
    return "";
}

function parseCardSortInt(card, key) {
    const raw = card[key];
    if (raw === undefined || raw === null || raw === "") {
        return NaN;
    }
    if (key === "set") {
        const match = String(raw).match(/#(\d+)#/);
        return match ? parseInt(match[1], 10) : NaN;
    }
    return parseInt(raw, 10);
}

function compareCards(a, b, sortBy, direction) {
    const dir = direction === "b" ? -1 : 1;
    const intFields = ["cost", "cardType", "landscape", "attack", "defense", "banlist", "set"];

    if (intFields.includes(sortBy)) {
        const aVal = parseCardSortInt(a, sortBy);
        const bVal = parseCardSortInt(b, sortBy);
        const aMissing = Number.isNaN(aVal);
        const bMissing = Number.isNaN(bVal);

        if (aMissing !== bMissing) {
            return aMissing ? 1 : -1;
        }
        if (!aMissing && aVal !== bVal) {
            return (aVal - bVal) * dir;
        }
    } else {
        const nameCmp = (a.name || "").localeCompare(b.name || "");
        if (nameCmp !== 0) {
            return nameCmp * dir;
        }
    }

    const tieName = (a.name || "").localeCompare(b.name || "");
    if (tieName !== 0) {
        return tieName;
    }
    return String(a.id || "").localeCompare(String(b.id || ""));
}

function packString(arr) {
    const counts = {};
    arr.forEach(function (x) { counts[x] = (counts[x] || 0) + 1; });
    var combinedValues = Object.keys(counts).map((element) => `${element}:${counts[element]}`);
    return combinedValues.join(',');
}

async function gzipAndBase64(data) {
    const encoder = new TextEncoder();
    const input = encoder.encode(data);

    const cs = new CompressionStream('gzip');
    const writer = cs.writable.getWriter();
    writer.write(input);
    writer.close();

    const compressed = await new Response(cs.readable).arrayBuffer();

    // Convert to Base64
    const bytes = new Uint8Array(compressed);
    let binary = "";
    bytes.forEach(b => binary += String.fromCharCode(b));

    return btoa(binary);
}

function deckToString() {
    var heroString = deck.hero != null ? deck.hero.id : "";
    var landscapeString = packString(deck.landscapes.map((x) => x.id));
    var cardString = packString(deck.cards.map((x) => x.id));
    if (heroString || landscapeString || cardString) {
        var data = [heroString, landscapeString, cardString].join(';');

        return data;
    }

    return "";
}

async function deckToQuery() {
    console.log(deck);
    var query = new URLSearchParams(document.location.search);
    var deckId = query.get("id");
    var heroString = deck.hero != null ? deck.hero.id : "";
    var landscapeString = packString(deck.landscapes.map((x) => x.id));
    var cardString = packString(deck.cards.map((x) => x.id));
    if (heroString || landscapeString || cardString) {
        var data = [heroString, landscapeString, cardString].join(';');

        if (history.pushState) {
            var output = await gzipAndBase64(data);
            var newurl = window.location.protocol + "//" + window.location.host + window.location.pathname + '?gzdeck=' + encodeURIComponent(output);
            if (deckId) {
                newurl += "&id=" + deckId;
            }
            window.history.pushState({ path: newurl }, '', newurl);
        }
    }
    else {
        var newurl = window.location.protocol + "//" + window.location.host + window.location.pathname;
        window.history.pushState({ path: newurl }, '', newurl);
    }
    
}

function getFormattedDateTime() {
    const currentDate = new Date();
    const months = ['01', '02', '03', '04', '05', '06', '07', '08', '09', '10', '11', '12'];
    const day = String(currentDate.getDate()).padStart(2, '0');
    const month = months[currentDate.getMonth()];
    const year = currentDate.getFullYear();

    let hours = currentDate.getHours();
    const minutes = String(currentDate.getMinutes()).padStart(2, '0');
    const ampm = hours >= 12 ? 'PM' : 'AM';

    // Convert hours from 24-hour format to 12-hour format
    hours = hours % 12;
    if (hours === 0) hours = 12;  // Adjust for midnight case (0 becomes 12)

    return `${month}/${day}/${year} ${hours}:${minutes} ${ampm}`;
}