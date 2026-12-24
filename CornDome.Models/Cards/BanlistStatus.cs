namespace CornDome.Models.Cards
{
    public enum BanlistStatus
    {
        Unlimited = 0,
        Banned = 1,
        Limited = 2,
        Confusing = 3
    }

    public static class BanlistStatusConverter
    {
        public static string ToDisplayString(BanlistStatus status)
        {
            return status switch
            {
                BanlistStatus.Unlimited => "Unlimited",
                BanlistStatus.Banned => "Banned",
                BanlistStatus.Limited => "1 Per Deck",
                BanlistStatus.Confusing => "Confusing",
                _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown banlist status.")
            };
        }
    }
}
