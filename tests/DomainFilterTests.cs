using Game_Manager_GoldKingZ;

internal static class DomainFilterTests
{
    internal static void Run(Action<bool> check)
    {
        string[] empty = [];
        string[] whitelist = [" https://www.OK.ru/ ", "https://site.ru/allowed/", "пример.рф"];

        void CheckCase(string input, string expectedName, IReadOnlyList<string> allowed, int mode = 2)
        {
            string actualName = DomainFilter.RemoveBlockedUrls(input, mode, allowed);
            bool blockedInChat = DomainFilter.ContainsBlockedUrl(input, mode, allowed);
            if (actualName != expectedName || blockedInChat != (expectedName != input))
                throw new Exception($"Domain filter mode {mode}: '{input}' produced '{actualName}', blocked={blockedInChat}");
            check(true);
        }

        CheckCase("alexander.kaplin", "alexander.kaplin", empty);
        CheckCase("site.com123", "site.com123", empty);
        CheckCase("site.com-fake", "site.com-fake", empty);
        CheckCase("site.ru", "", empty);
        CheckCase("site.ru now", " now", empty);
        CheckCase("site .ru", "site .ru", empty);
        CheckCase("site. ru", "site. ru", empty);
        CheckCase("site . ru", "site . ru", empty);
        CheckCase("gg. pro player", "gg. pro player", empty);
        CheckCase("abc.ru abc.ruzzz", " abc.ruzzz", empty);
        CheckCase("abc.ru abc.ru", " ", empty);
        CheckCase("see (www.site.RU), now", "see (), now", empty);
        CheckCase("игрок пример.рф", "игрок ", empty);
        CheckCase("https://sub.site.RU/path", "", empty);
        CheckCase("xn--e1afmkfd.xn--p1ai", "", empty);
        CheckCase("go ok.ru now", "go ok.ru now", whitelist);
        CheckCase("ok.ru site.ru", "ok.ru ", whitelist);
        CheckCase("play.ok.ru", "", whitelist);
        CheckCase("https://WWW.site.RU/ALLOWED/", "https://WWW.site.RU/ALLOWED/", whitelist);
        CheckCase("site.ru/allowed/extra", "", whitelist);
        CheckCase("site.ru", "", whitelist);
        CheckCase("xn--e1afmkfd.xn--p1ai/path", "xn--e1afmkfd.xn--p1ai/path", whitelist);
        CheckCase("пример.рф/path", "пример.рф/path", ["xn--e1afmkfd.xn--p1ai/path"]);
        CheckCase("site.ru", "site.ru", empty, mode: 0);
        CheckCase("site.ru", "site.ru", empty, mode: 1);
        CheckCase("site.ru", "", empty, mode: 3);
        CheckCase("192.0.2.1", "192.0.2.1", empty, mode: 3);
    }
}
