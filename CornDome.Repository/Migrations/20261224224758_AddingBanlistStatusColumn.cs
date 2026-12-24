using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CornDome.Repository.Migrations;

/// <inheritdoc />
public partial class _20261224224758_AddingBanlistStatusColumn : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "BanlistStatus",
            table: "card",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.Sql("""
            UPDATE card SET BanlistStatus = 1 WHERE LOWER(Name) IN (
                'grand prix', 'abnegator', 'beach ball', 'cute overload', 'drop zone',
                'kung fu power', 'mace stump', 'pentacutie', 'phoenix talisman',
                'platypus', 'quick pick me up', 'resonant spellhold', 'royal prosperity',
                'singing sword', 'tailgator', 'tandem bike', 'void thimble',
                'wake up call', 'x-ray specs'
            );
            """);

        migrationBuilder.Sql("""
            UPDATE card SET BanlistStatus = 2 WHERE LOWER(Name) IN (
                'ancient magic pharaoh dragon', 'blizzard born', 'brilliant flare',
                'clone', 'crystal ball', 'glorious gramophone', 'gnome snot', 'goat',
                'ham fist', 'happy ghost lucky', 'impossible possum', 'lime slimey',
                'marshuko, the stalker', 'math potion', 'propagator',
                'subliminal strength', 'sword horn', 'tome of ankhs', 'trial by fire',
                'twinsies', 'unempty coffin'
            );
            """);

        migrationBuilder.Sql("""
            UPDATE card SET BanlistStatus = 3 WHERE LOWER(Name) IN (
                'neptr', 'burly lumberjack', 'crust crusher', 'cyclops',
                'holographic rabbit', 'learning center'
            );
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "BanlistStatus",
            table: "card");
    }
}
