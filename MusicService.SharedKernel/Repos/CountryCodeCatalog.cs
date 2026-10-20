using System.Runtime.CompilerServices;

namespace MusicService.SharedKernel.Repos
{
    /// <summary>
    /// In-memory каталог кодов стран ISO 3166-1 alpha-2 (249 кодов).
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Назначение.</b> Предоставляет полный перечень двухбуквенных кодов стран
    /// (например, <c>"RU"</c>, <c>"US"</c>) для валидации и отображения в UI.
    /// Используется как единый справочник во всех bounded context'ах
    /// (<c>Music</c>, <c>Auth</c> и т.д.), поэтому живёт в <c>SharedKernel</c>.
    /// </para>
    /// <para>
    /// <b>Статические поля.</b> Для каждого кода объявлено <c>public static readonly</c>
    /// поле с именем страны (например, <see cref="Russia"/>, <see cref="UnitedStates"/>).
    /// Это даёт:
    /// <list type="bullet">
    ///   <item>IntelliSense и автодополнение в IDE;</item>
    ///   <item>гарантию единственного экземпляра: <c>CountryCodeCatalog.Russia</c> —
    ///         это тот же объект, что и в <see cref="GetAsyncEnumerator"/> (полезно для
    ///         <see cref="object.ReferenceEquals"/> и кэшей по ссылке);</item>
    ///   <item>компактный код без <c>new CountryCode("RU")</c> в горячих путях.</item>
    /// </list>
    /// </para>
    /// <para>
    /// <b>Неизменяемость.</b> Набор кодов — часть международного стандарта ISO 3166-1,
    /// он не редактируется во время работы. Реализован <see cref="IReadOnlyCatalog{T}"/>,
    /// а не <see cref="ICatalog{T}"/>. Обновление стандарта — релиз кода, не runtime-операция.
    /// </para>
    /// <para>
    /// <b>Потокобезопасность.</b> После инициализации экземпляр полностью иммутабелен.
    /// Регистрируется как Singleton; безопасен для параллельных вызовов.
    /// </para>
    /// <para>
    /// <b>Сложность.</b> <see cref="ContainsAsync"/> — O(1) за счёт
    /// <see cref="HashSet{T}"/>. <see cref="CountAsync"/> / <see cref="AnyAsync"/> — O(1).
    /// Перечисление — O(n), n = 249.
    /// </para>
    /// <para>
    /// <b>Равенство.</b> Уникальность определяется <see cref="CountryCode"/>:
    /// <c>Equals</c>/<c>GetHashCode</c> регистронезависимы, вход нормализуется
    /// в верхний регистр. Поэтому <c>"ru"</c>, <c>"RU"</c> и <c>"rU"</c> — один элемент.
    /// </para>
    /// </remarks>
    public sealed class CountryCodeCatalog : IReadOnlyCatalog<CountryCode>
    {

        #region Статические поля по кодам ISO 3166-1 alpha-2.

        /// <summary>
        /// Андорра
        /// </summary>
        public static readonly CountryCode Andorra = new("AD");
        /// <summary>
        /// Объединённые Арабские Эмираты
        /// </summary>
        public static readonly CountryCode UnitedArabEmirates = new("AE");
        /// <summary>
        /// Афганистан
        /// </summary>
        public static readonly CountryCode Afghanistan = new("AF");
        /// <summary>
        /// Антигуа и Барбуда
        /// </summary>
        public static readonly CountryCode AntiguaAndBarbuda = new("AG");
        /// <summary>
        /// Ангилья
        /// </summary>
        public static readonly CountryCode Anguilla = new("AI");
        /// <summary>
        /// Албания
        /// </summary>
        public static readonly CountryCode Albania = new("AL");
        /// <summary>
        /// Армения
        /// </summary>
        public static readonly CountryCode Armenia = new("AM");
        /// <summary>
        /// Ангола
        /// </summary>
        public static readonly CountryCode Angola = new("AO");
        /// <summary>
        /// Антарктида
        /// </summary>
        public static readonly CountryCode Antarctica = new("AQ");
        /// <summary>
        /// Аргентина
        /// </summary>
        public static readonly CountryCode Argentina = new("AR");
        /// <summary>
        /// Американское Самоа
        /// </summary>
        public static readonly CountryCode AmericanSamoa = new("AS");
        /// <summary>
        /// Австрия
        /// </summary>
        public static readonly CountryCode Austria = new("AT");
        /// <summary>
        /// Австралия
        /// </summary>
        public static readonly CountryCode Australia = new("AU");
        /// <summary>
        /// Аруба
        /// </summary>
        public static readonly CountryCode Aruba = new("AW");
        /// <summary>
        /// Аландские острова
        /// </summary>
        public static readonly CountryCode AlandIslands = new("AX");
        /// <summary>
        /// Азербайджан
        /// </summary>
        public static readonly CountryCode Azerbaijan = new("AZ");
        /// <summary>
        /// Босния и Герцеговина
        /// </summary>
        public static readonly CountryCode BosniaAndHerzegovina = new("BA");
        /// <summary>
        /// Барбадос
        /// </summary>
        public static readonly CountryCode Barbados = new("BB");
        /// <summary>
        /// Бангладеш
        /// </summary>
        public static readonly CountryCode Bangladesh = new("BD");
        /// <summary>
        /// Бельгия
        /// </summary>
        public static readonly CountryCode Belgium = new("BE");
        /// <summary>
        /// Буркина-Фасо
        /// </summary>
        public static readonly CountryCode BurkinaFaso = new("BF");
        /// <summary>
        /// Болгария
        /// </summary>
        public static readonly CountryCode Bulgaria = new("BG");
        /// <summary>
        /// Бахрейн
        /// </summary>
        public static readonly CountryCode Bahrain = new("BH");
        /// <summary>
        /// Бурунди
        /// </summary>
        public static readonly CountryCode Burundi = new("BI");
        /// <summary>
        /// Бенин
        /// </summary>
        public static readonly CountryCode Benin = new("BJ");
        /// <summary>
        /// Сен-Бартелеми
        /// </summary>
        public static readonly CountryCode SaintBarthelemy = new("BL");
        /// <summary>
        /// Бермуды
        /// </summary>
        public static readonly CountryCode Bermuda = new("BM");
        /// <summary>
        /// Бруней
        /// </summary>
        public static readonly CountryCode Brunei = new("BN");
        /// <summary>
        /// Боливия
        /// </summary>
        public static readonly CountryCode Bolivia = new("BO");
        /// <summary>
        /// Карибские Нидерланды (Бонайре, Синт-Эстатиус и Саба)
        /// </summary>
        public static readonly CountryCode CaribbeanNetherlands = new("BQ");
        /// <summary>
        /// Бразилия
        /// </summary>
        public static readonly CountryCode Brazil = new("BR");
        /// <summary>
        /// Багамы
        /// </summary>
        public static readonly CountryCode Bahamas = new("BS");
        /// <summary>
        /// Бутан
        /// </summary>
        public static readonly CountryCode Bhutan = new("BT");
        /// <summary>
        /// Остров Буве
        /// </summary>
        public static readonly CountryCode BouvetIsland = new("BV");
        /// <summary>
        /// Ботсвана
        /// </summary>
        public static readonly CountryCode Botswana = new("BW");
        /// <summary>
        /// Беларусь
        /// </summary>
        public static readonly CountryCode Belarus = new("BY");
        /// <summary>
        /// Белиз
        /// </summary>
        public static readonly CountryCode Belize = new("BZ");
        /// <summary>
        /// Канада
        /// </summary>
        public static readonly CountryCode Canada = new("CA");
        /// <summary>
        /// Кокосовые острова
        /// </summary>
        public static readonly CountryCode CocosKeelingIslands = new("CC");
        /// <summary>
        /// Демократическая Республика Конго
        /// </summary>
        public static readonly CountryCode DRCongo = new("CD");
        /// <summary>
        /// Центральноафриканская Республика
        /// </summary>
        public static readonly CountryCode CentralAfricanRepublic = new("CF");
        /// <summary>
        /// Республика Конго
        /// </summary>
        public static readonly CountryCode RepublicOfTheCongo = new("CG");
        /// <summary>
        /// Швейцария
        /// </summary>
        public static readonly CountryCode Switzerland = new("CH");
        /// <summary>
        /// Кот-д’Ивуар
        /// </summary>
        public static readonly CountryCode CoteDIvoire = new("CI");
        /// <summary>
        /// Острова Кука
        /// </summary>
        public static readonly CountryCode CookIslands = new("CK");
        /// <summary>
        /// Чили
        /// </summary>
        public static readonly CountryCode Chile = new("CL");
        /// <summary>
        /// Камерун
        /// </summary>
        public static readonly CountryCode Cameroon = new("CM");
        /// <summary>
        /// Китай
        /// </summary>
        public static readonly CountryCode China = new("CN");
        /// <summary>
        /// Колумбия
        /// </summary>
        public static readonly CountryCode Colombia = new("CO");
        /// <summary>
        /// Коста-Рика
        /// </summary>
        public static readonly CountryCode CostaRica = new("CR");
        /// <summary>
        /// Куба
        /// </summary>
        public static readonly CountryCode Cuba = new("CU");
        /// <summary>
        /// Кабо-Верде
        /// </summary>
        public static readonly CountryCode CapeVerde = new("CV");
        /// <summary>
        /// Кюрасао
        /// </summary>
        public static readonly CountryCode Curacao = new("CW");
        /// <summary>
        /// Остров Рождества
        /// </summary>
        public static readonly CountryCode ChristmasIsland = new("CX");
        /// <summary>
        /// Кипр
        /// </summary>
        public static readonly CountryCode Cyprus = new("CY");
        /// <summary>
        /// Чехия
        /// </summary>
        public static readonly CountryCode Czechia = new("CZ");
        /// <summary>
        /// Германия
        /// </summary>
        public static readonly CountryCode Germany = new("DE");
        /// <summary>
        /// Джибути
        /// </summary>
        public static readonly CountryCode Djibouti = new("DJ");
        /// <summary>
        /// Дания
        /// </summary>
        public static readonly CountryCode Denmark = new("DK");
        /// <summary>
        /// Доминика
        /// </summary>
        public static readonly CountryCode Dominica = new("DM");
        /// <summary>
        /// Доминиканская Республика
        /// </summary>
        public static readonly CountryCode DominicanRepublic = new("DO");
        /// <summary>
        /// Алжир
        /// </summary>
        public static readonly CountryCode Algeria = new("DZ");
        /// <summary>
        /// Эквадор
        /// </summary>
        public static readonly CountryCode Ecuador = new("EC");
        /// <summary>
        /// Эстония
        /// </summary>
        public static readonly CountryCode Estonia = new("EE");
        /// <summary>
        /// Египет
        /// </summary>
        public static readonly CountryCode Egypt = new("EG");
        /// <summary>
        /// Западная Сахара
        /// </summary>
        public static readonly CountryCode WesternSahara = new("EH");
        /// <summary>
        /// Эритрея
        /// </summary>
        public static readonly CountryCode Eritrea = new("ER");
        /// <summary>
        /// Испания
        /// </summary>
        public static readonly CountryCode Spain = new("ES");
        /// <summary>
        /// Эфиопия
        /// </summary>
        public static readonly CountryCode Ethiopia = new("ET");
        /// <summary>
        /// Финляндия
        /// </summary>
        public static readonly CountryCode Finland = new("FI");
        /// <summary>
        /// Фиджи
        /// </summary>
        public static readonly CountryCode Fiji = new("FJ");
        /// <summary>
        /// Фолклендские острова
        /// </summary>
        public static readonly CountryCode FalklandIslands = new("FK");
        /// <summary>
        /// Микронезия
        /// </summary>
        public static readonly CountryCode Micronesia = new("FM");
        /// <summary>
        /// Фарерские острова
        /// </summary>
        public static readonly CountryCode FaroeIslands = new("FO");
        /// <summary>
        /// Франция
        /// </summary>
        public static readonly CountryCode France = new("FR");
        /// <summary>
        /// Габон
        /// </summary>
        public static readonly CountryCode Gabon = new("GA");
        /// <summary>
        /// Великобритания
        /// </summary>
        public static readonly CountryCode UnitedKingdom = new("GB");
        /// <summary>
        /// Гренада
        /// </summary>
        public static readonly CountryCode Grenada = new("GD");
        /// <summary>
        /// Грузия
        /// </summary>
        public static readonly CountryCode Georgia = new("GE");
        /// <summary>
        /// Французская Гвиана
        /// </summary>
        public static readonly CountryCode FrenchGuiana = new("GF");
        /// <summary>
        /// Гернси
        /// </summary>
        public static readonly CountryCode Guernsey = new("GG");
        /// <summary>
        /// Гана
        /// </summary>
        public static readonly CountryCode Ghana = new("GH");
        /// <summary>
        /// Гибралтар
        /// </summary>
        public static readonly CountryCode Gibraltar = new("GI");
        /// <summary>
        /// Гренландия
        /// </summary>
        public static readonly CountryCode Greenland = new("GL");
        /// <summary>
        /// Гамбия
        /// </summary>
        public static readonly CountryCode Gambia = new("GM");
        /// <summary>
        /// Гвинея
        /// </summary>
        public static readonly CountryCode Guinea = new("GN");
        /// <summary>
        /// Гваделупа
        /// </summary>
        public static readonly CountryCode Guadeloupe = new("GP");
        /// <summary>
        /// Экваториальная Гвинея
        /// </summary>
        public static readonly CountryCode EquatorialGuinea = new("GQ");
        /// <summary>
        /// Греция
        /// </summary>
        public static readonly CountryCode Greece = new("GR");
        /// <summary>
        /// Южная Георгия и Южные Сандвичевы острова
        /// </summary>
        public static readonly CountryCode SouthGeorgiaAndTheSouthSandwichIslands = new("GS");
        /// <summary>
        /// Гватемала
        /// </summary>
        public static readonly CountryCode Guatemala = new("GT");
        /// <summary>
        /// Гуам
        /// </summary>
        public static readonly CountryCode Guam = new("GU");
        /// <summary>
        /// Гвинея-Бисау
        /// </summary>
        public static readonly CountryCode GuineaBissau = new("GW");
        /// <summary>
        /// Гайана
        /// </summary>
        public static readonly CountryCode Guyana = new("GY");
        /// <summary>
        /// Гонконг
        /// </summary>
        public static readonly CountryCode HongKong = new("HK");
        /// <summary>
        /// Остров Херд и острова Макдональд
        /// </summary>
        public static readonly CountryCode HeardIslandAndMcDonaldIslands = new("HM");
        /// <summary>
        /// Гондурас
        /// </summary>
        public static readonly CountryCode Honduras = new("HN");
        /// <summary>
        /// Хорватия
        /// </summary>
        public static readonly CountryCode Croatia = new("HR");
        /// <summary>
        /// Гаити
        /// </summary>
        public static readonly CountryCode Haiti = new("HT");
        /// <summary>
        /// Венгрия
        /// </summary>
        public static readonly CountryCode Hungary = new("HU");
        /// <summary>
        /// Индонезия
        /// </summary>
        public static readonly CountryCode Indonesia = new("ID");
        /// <summary>
        /// Ирландия
        /// </summary>
        public static readonly CountryCode Ireland = new("IE");
        /// <summary>
        /// Израиль
        /// </summary>
        public static readonly CountryCode Israel = new("IL");
        /// <summary>
        /// Остров Мэн
        /// </summary>
        public static readonly CountryCode IsleOfMan = new("IM");
        /// <summary>
        /// Индия
        /// </summary>
        public static readonly CountryCode India = new("IN");
        /// <summary>
        /// Британская территория в Индийском океане
        /// </summary>
        public static readonly CountryCode BritishIndianOceanTerritory = new("IO");
        /// <summary>
        /// Ирак
        /// </summary>
        public static readonly CountryCode Iraq = new("IQ");
        /// <summary>
        /// Иран
        /// </summary>
        public static readonly CountryCode Iran = new("IR");
        /// <summary>
        /// Исландия
        /// </summary>
        public static readonly CountryCode Iceland = new("IS");
        /// <summary>
        /// Италия
        /// </summary>
        public static readonly CountryCode Italy = new("IT");
        /// <summary>
        /// Джерси
        /// </summary>
        public static readonly CountryCode Jersey = new("JE");
        /// <summary>
        /// Ямайка
        /// </summary>
        public static readonly CountryCode Jamaica = new("JM");
        /// <summary>
        /// Иордания
        /// </summary>
        public static readonly CountryCode Jordan = new("JO");
        /// <summary>
        /// Япония
        /// </summary>
        public static readonly CountryCode Japan = new("JP");
        /// <summary>
        /// Кения
        /// </summary>
        public static readonly CountryCode Kenya = new("KE");
        /// <summary>
        /// Кыргызстан
        /// </summary>
        public static readonly CountryCode Kyrgyzstan = new("KG");
        /// <summary>
        /// Камбоджа
        /// </summary>
        public static readonly CountryCode Cambodia = new("KH");
        /// <summary>
        /// Кирибати
        /// </summary>
        public static readonly CountryCode Kiribati = new("KI");
        /// <summary>
        /// Коморы
        /// </summary>
        public static readonly CountryCode Comoros = new("KM");
        /// <summary>
        /// Сент-Китс и Невис
        /// </summary>
        public static readonly CountryCode SaintKittsAndNevis = new("KN");
        /// <summary>
        /// Северная Корея
        /// </summary>
        public static readonly CountryCode NorthKorea = new("KP");
        /// <summary>
        /// Южная Корея
        /// </summary>
        public static readonly CountryCode SouthKorea = new("KR");
        /// <summary>
        /// Кувейт
        /// </summary>
        public static readonly CountryCode Kuwait = new("KW");
        /// <summary>
        /// Каймановы острова
        /// </summary>
        public static readonly CountryCode CaymanIslands = new("KY");
        /// <summary>
        /// Казахстан
        /// </summary>
        public static readonly CountryCode Kazakhstan = new("KZ");
        /// <summary>
        /// Лаос
        /// </summary>
        public static readonly CountryCode Laos = new("LA");
        /// <summary>
        /// Ливан
        /// </summary>
        public static readonly CountryCode Lebanon = new("LB");
        /// <summary>
        /// Сент-Люсия
        /// </summary>
        public static readonly CountryCode SaintLucia = new("LC");
        /// <summary>
        /// Лихтенштейн
        /// </summary>
        public static readonly CountryCode Liechtenstein = new("LI");
        /// <summary>
        /// Шри-Ланка
        /// </summary>
        public static readonly CountryCode SriLanka = new("LK");
        /// <summary>
        /// Либерия
        /// </summary>
        public static readonly CountryCode Liberia = new("LR");
        /// <summary>
        /// Лесото
        /// </summary>
        public static readonly CountryCode Lesotho = new("LS");
        /// <summary>
        /// Литва
        /// </summary>
        public static readonly CountryCode Lithuania = new("LT");
        /// <summary>
        /// Люксембург
        /// </summary>
        public static readonly CountryCode Luxembourg = new("LU");
        /// <summary>
        /// Латвия
        /// </summary>
        public static readonly CountryCode Latvia = new("LV");
        /// <summary>
        /// Ливия
        /// </summary>
        public static readonly CountryCode Libya = new("LY");
        /// <summary>
        /// Марокко
        /// </summary>
        public static readonly CountryCode Morocco = new("MA");
        /// <summary>
        /// Монако
        /// </summary>
        public static readonly CountryCode Monaco = new("MC");
        /// <summary>
        /// Молдова
        /// </summary>
        public static readonly CountryCode Moldova = new("MD");
        /// <summary>
        /// Черногория
        /// </summary>
        public static readonly CountryCode Montenegro = new("ME");
        /// <summary>
        /// Сен-Мартен
        /// </summary>
        public static readonly CountryCode SaintMartin = new("MF");
        /// <summary>
        /// Мадагаскар
        /// </summary>
        public static readonly CountryCode Madagascar = new("MG");
        /// <summary>
        /// Маршалловы острова
        /// </summary>
        public static readonly CountryCode MarshallIslands = new("MH");
        /// <summary>
        /// Северная Македония
        /// </summary>
        public static readonly CountryCode NorthMacedonia = new("MK");
        /// <summary>
        /// Мали
        /// </summary>
        public static readonly CountryCode Mali = new("ML");
        /// <summary>
        /// Мьянма
        /// </summary>
        public static readonly CountryCode Myanmar = new("MM");
        /// <summary>
        /// Монголия
        /// </summary>
        public static readonly CountryCode Mongolia = new("MN");
        /// <summary>
        /// Макао
        /// </summary>
        public static readonly CountryCode Macao = new("MO");
        /// <summary>
        /// Северные Марианские острова
        /// </summary>
        public static readonly CountryCode NorthernMarianaIslands = new("MP");
        /// <summary>
        /// Мартиника
        /// </summary>
        public static readonly CountryCode Martinique = new("MQ");
        /// <summary>
        /// Мавритания
        /// </summary>
        public static readonly CountryCode Mauritania = new("MR");
        /// <summary>
        /// Монтсеррат
        /// </summary>
        public static readonly CountryCode Montserrat = new("MS");
        /// <summary>
        /// Мальта
        /// </summary>
        public static readonly CountryCode Malta = new("MT");
        /// <summary>
        /// Маврикий
        /// </summary>
        public static readonly CountryCode Mauritius = new("MU");
        /// <summary>
        /// Мальдивы
        /// </summary>
        public static readonly CountryCode Maldives = new("MV");
        /// <summary>
        /// Малави
        /// </summary>
        public static readonly CountryCode Malawi = new("MW");
        /// <summary>
        /// Мексика
        /// </summary>
        public static readonly CountryCode Mexico = new("MX");
        /// <summary>
        /// Малайзия
        /// </summary>
        public static readonly CountryCode Malaysia = new("MY");
        /// <summary>
        /// Мозамбик
        /// </summary>
        public static readonly CountryCode Mozambique = new("MZ");
        /// <summary>
        /// Намибия
        /// </summary>
        public static readonly CountryCode Namibia = new("NA");
        /// <summary>
        /// Новая Каледония
        /// </summary>
        public static readonly CountryCode NewCaledonia = new("NC");
        /// <summary>
        /// Нигер
        /// </summary>
        public static readonly CountryCode Niger = new("NE");
        /// <summary>
        /// Остров Норфолк
        /// </summary>
        public static readonly CountryCode NorfolkIsland = new("NF");
        /// <summary>
        /// Нигерия
        /// </summary>
        public static readonly CountryCode Nigeria = new("NG");
        /// <summary>
        /// Никарагуа
        /// </summary>
        public static readonly CountryCode Nicaragua = new("NI");
        /// <summary>
        /// Нидерланды
        /// </summary>
        public static readonly CountryCode Netherlands = new("NL");
        /// <summary>
        /// Норвегия
        /// </summary>
        public static readonly CountryCode Norway = new("NO");
        /// <summary>
        /// Непал
        /// </summary>
        public static readonly CountryCode Nepal = new("NP");
        /// <summary>
        /// Науру
        /// </summary>
        public static readonly CountryCode Nauru = new("NR");
        /// <summary>
        /// Ниуэ
        /// </summary>
        public static readonly CountryCode Niue = new("NU");
        /// <summary>
        /// Новая Зеландия
        /// </summary>
        public static readonly CountryCode NewZealand = new("NZ");
        /// <summary>
        /// Оман
        /// </summary>
        public static readonly CountryCode Oman = new("OM");
        /// <summary>
        /// Панама
        /// </summary>
        public static readonly CountryCode Panama = new("PA");
        /// <summary>
        /// Перу
        /// </summary>
        public static readonly CountryCode Peru = new("PE");
        /// <summary>
        /// Французская Полинезия
        /// </summary>
        public static readonly CountryCode FrenchPolynesia = new("PF");
        /// <summary>
        /// Папуа — Новая Гвинея
        /// </summary>
        public static readonly CountryCode PapuaNewGuinea = new("PG");
        /// <summary>
        /// Филиппины
        /// </summary>
        public static readonly CountryCode Philippines = new("PH");
        /// <summary>
        /// Пакистан
        /// </summary>
        public static readonly CountryCode Pakistan = new("PK");
        /// <summary>
        /// Польша
        /// </summary>
        public static readonly CountryCode Poland = new("PL");
        /// <summary>
        /// Сен-Пьер и Микелон
        /// </summary>
        public static readonly CountryCode SaintPierreAndMiquelon = new("PM");
        /// <summary>
        /// Острова Питкэрн
        /// </summary>
        public static readonly CountryCode PitcairnIslands = new("PN");
        /// <summary>
        /// Пуэрто-Рико
        /// </summary>
        public static readonly CountryCode PuertoRico = new("PR");
        /// <summary>
        /// Палестина
        /// </summary>
        public static readonly CountryCode Palestine = new("PS");
        /// <summary>
        /// Португалия
        /// </summary>
        public static readonly CountryCode Portugal = new("PT");
        /// <summary>
        /// Палау
        /// </summary>
        public static readonly CountryCode Palau = new("PW");
        /// <summary>
        /// Парагвай
        /// </summary>
        public static readonly CountryCode Paraguay = new("PY");
        /// <summary>
        /// Катар
        /// </summary>
        public static readonly CountryCode Qatar = new("QA");
        /// <summary>
        /// Реюньон
        /// </summary>
        public static readonly CountryCode Reunion = new("RE");
        /// <summary>
        /// Румыния
        /// </summary>
        public static readonly CountryCode Romania = new("RO");
        /// <summary>
        /// Сербия
        /// </summary>
        public static readonly CountryCode Serbia = new("RS");
        /// <summary>
        /// Россия
        /// </summary>
        public static readonly CountryCode Russia = new("RU");
        /// <summary>
        /// Руанда
        /// </summary>
        public static readonly CountryCode Rwanda = new("RW");
        /// <summary>
        /// Саудовская Аравия
        /// </summary>
        public static readonly CountryCode SaudiArabia = new("SA");
        /// <summary>
        /// Соломоновы Острова
        /// </summary>
        public static readonly CountryCode SolomonIslands = new("SB");
        /// <summary>
        /// Сейшельские Острова
        /// </summary>
        public static readonly CountryCode Seychelles = new("SC");
        /// <summary>
        /// Судан
        /// </summary>
        public static readonly CountryCode Sudan = new("SD");
        /// <summary>
        /// Швеция
        /// </summary>
        public static readonly CountryCode Sweden = new("SE");
        /// <summary>
        /// Сингапур
        /// </summary>
        public static readonly CountryCode Singapore = new("SG");
        /// <summary>
        /// Остров Святой Елены
        /// </summary>
        public static readonly CountryCode SaintHelena = new("SH");
        /// <summary>
        /// Словения
        /// </summary>
        public static readonly CountryCode Slovenia = new("SI");
        /// <summary>
        /// Шпицберген и Ян-Майен
        /// </summary>
        public static readonly CountryCode SvalbardAndJanMayen = new("SJ");
        /// <summary>
        /// Словакия
        /// </summary>
        public static readonly CountryCode Slovakia = new("SK");
        /// <summary>
        /// Сьерра-Леоне
        /// </summary>
        public static readonly CountryCode SierraLeone = new("SL");
        /// <summary>
        /// Сан-Марино
        /// </summary>
        public static readonly CountryCode SanMarino = new("SM");
        /// <summary>
        /// Сенегал
        /// </summary>
        public static readonly CountryCode Senegal = new("SN");
        /// <summary>
        /// Сомали
        /// </summary>
        public static readonly CountryCode Somalia = new("SO");
        /// <summary>
        /// Суринам
        /// </summary>
        public static readonly CountryCode Suriname = new("SR");
        /// <summary>
        /// Южный Судан
        /// </summary>
        public static readonly CountryCode SouthSudan = new("SS");
        /// <summary>
        /// Сан-Томе и Принсипи
        /// </summary>
        public static readonly CountryCode SaoTomeAndPrincipe = new("ST");
        /// <summary>
        /// Сальвадор
        /// </summary>
        public static readonly CountryCode ElSalvador = new("SV");
        /// <summary>
        /// Синт-Мартен
        /// </summary>
        public static readonly CountryCode SintMaarten = new("SX");
        /// <summary>
        /// Сирия
        /// </summary>
        public static readonly CountryCode Syria = new("SY");
        /// <summary>
        /// Эсватини
        /// </summary>
        public static readonly CountryCode Eswatini = new("SZ");
        /// <summary>
        /// Тёркс и Кайкос
        /// </summary>
        public static readonly CountryCode TurksAndCaicosIslands = new("TC");
        /// <summary>
        /// Чад
        /// </summary>
        public static readonly CountryCode Chad = new("TD");
        /// <summary>
        /// Французские Южные и Антарктические территории
        /// </summary>
        public static readonly CountryCode FrenchSouthernTerritories = new("TF");
        /// <summary>
        /// Того
        /// </summary>
        public static readonly CountryCode Togo = new("TG");
        /// <summary>
        /// Таиланд
        /// </summary>
        public static readonly CountryCode Thailand = new("TH");
        /// <summary>
        /// Таджикистан
        /// </summary>
        public static readonly CountryCode Tajikistan = new("TJ");
        /// <summary>
        /// Токелау
        /// </summary>
        public static readonly CountryCode Tokelau = new("TK");
        /// <summary>
        /// Восточный Тимор
        /// </summary>
        public static readonly CountryCode TimorLeste = new("TL");
        /// <summary>
        /// Туркменистан
        /// </summary>
        public static readonly CountryCode Turkmenistan = new("TM");
        /// <summary>
        /// Тунис
        /// </summary>
        public static readonly CountryCode Tunisia = new("TN");
        /// <summary>
        /// Тонга
        /// </summary>
        public static readonly CountryCode Tonga = new("TO");
        /// <summary>
        /// Турция
        /// </summary>
        public static readonly CountryCode Turkey = new("TR");
        /// <summary>
        /// Тринидад и Тобаго
        /// </summary>
        public static readonly CountryCode TrinidadAndTobago = new("TT");
        /// <summary>
        /// Тувалу
        /// </summary>
        public static readonly CountryCode Tuvalu = new("TV");
        /// <summary>
        /// Тайвань
        /// </summary>
        public static readonly CountryCode Taiwan = new("TW");
        /// <summary>
        /// Танзания
        /// </summary>
        public static readonly CountryCode Tanzania = new("TZ");
        /// <summary>
        /// Украина
        /// </summary>
        public static readonly CountryCode Ukraine = new("UA");
        /// <summary>
        /// Уганда
        /// </summary>
        public static readonly CountryCode Uganda = new("UG");
        /// <summary>
        /// Внешние малые острова США
        /// </summary>
        public static readonly CountryCode UnitedStatesMinorOutlyingIslands = new("UM");
        /// <summary>
        /// Соединённые Штаты Америки
        /// </summary>
        public static readonly CountryCode UnitedStates = new("US");
        /// <summary>
        /// Уругвай
        /// </summary>
        public static readonly CountryCode Uruguay = new("UY");
        /// <summary>
        /// Узбекистан
        /// </summary>
        public static readonly CountryCode Uzbekistan = new("UZ");
        /// <summary>
        /// Ватикан
        /// </summary>
        public static readonly CountryCode HolySee = new("VA");
        /// <summary>
        /// Сент-Винсент и Гренадины
        /// </summary>
        public static readonly CountryCode SaintVincentAndTheGrenadines = new("VC");
        /// <summary>
        /// Венесуэла
        /// </summary>
        public static readonly CountryCode Venezuela = new("VE");
        /// <summary>
        /// Британские Виргинские острова
        /// </summary>
        public static readonly CountryCode BritishVirginIslands = new("VG");
        /// <summary>
        /// Виргинские острова США
        /// </summary>
        public static readonly CountryCode USVirginIslands = new("VI");
        /// <summary>
        /// Вьетнам
        /// </summary>
        public static readonly CountryCode Vietnam = new("VN");
        /// <summary>
        /// Вануату
        /// </summary>
        public static readonly CountryCode Vanuatu = new("VU");
        /// <summary>
        /// Уоллис и Футуна
        /// </summary>
        public static readonly CountryCode WallisAndFutuna = new("WF");
        /// <summary>
        /// Самоа
        /// </summary>
        public static readonly CountryCode Samoa = new("WS");
        /// <summary>
        /// Йемен
        /// </summary>
        public static readonly CountryCode Yemen = new("YE");
        /// <summary>
        /// Майотта
        /// </summary>
        public static readonly CountryCode Mayotte = new("YT");
        /// <summary>
        /// Южно-Африканская Республика
        /// </summary>
        public static readonly CountryCode SouthAfrica = new("ZA");
        /// <summary>
        /// Замбия
        /// </summary>
        public static readonly CountryCode Zambia = new("ZM");
        /// <summary>
        /// Зимбабве
        /// </summary>
        public static readonly CountryCode Zimbabwe = new("ZW");

        #endregion

        private static readonly HashSet<CountryCode> codeSet =
            [
            Andorra, UnitedArabEmirates, Afghanistan, AntiguaAndBarbuda, Anguilla, Albania,
            Armenia, Angola, Antarctica, Argentina, AmericanSamoa, Austria, Australia,
            Aruba, AlandIslands, Azerbaijan,
            
            BosniaAndHerzegovina, Barbados, Bangladesh, Belgium, BurkinaFaso, Bulgaria,
            Bahrain, Burundi, Benin, SaintBarthelemy, Bermuda, Brunei, Bolivia,
            CaribbeanNetherlands, Brazil, Bahamas, Bhutan, BouvetIsland, Botswana,
            Belarus, Belize,
            
            Canada, CocosKeelingIslands, DRCongo, CentralAfricanRepublic, RepublicOfTheCongo,
            Switzerland, CoteDIvoire, CookIslands, Chile, Cameroon, China, Colombia,
            CostaRica, Cuba, CapeVerde, Curacao, ChristmasIsland, Cyprus, Czechia,
            
            Germany, Djibouti, Denmark, Dominica, DominicanRepublic, Algeria,
            
            Ecuador, Estonia, Egypt, WesternSahara, Eritrea, Spain, Ethiopia,
            
            Finland, Fiji, FalklandIslands, Micronesia, FaroeIslands, France,
            
            Gabon, UnitedKingdom, Grenada, Georgia, FrenchGuiana, Guernsey, Ghana,
            Gibraltar, Greenland, Gambia, Guinea, Guadeloupe, EquatorialGuinea, Greece,
            SouthGeorgiaAndTheSouthSandwichIslands, Guatemala, Guam, GuineaBissau, Guyana,
            
            HongKong, HeardIslandAndMcDonaldIslands, Honduras, Croatia, Haiti, Hungary,
            
            Indonesia, Ireland, Israel, IsleOfMan, India, BritishIndianOceanTerritory,
            Iraq, Iran, Iceland, Italy,
            
            Jersey, Jamaica, Jordan, Japan,
            
            Kenya, Kyrgyzstan, Cambodia, Kiribati, Comoros, SaintKittsAndNevis,
            NorthKorea, SouthKorea, Kuwait, CaymanIslands, Kazakhstan,
            
            Laos, Lebanon, SaintLucia, Liechtenstein, SriLanka, Liberia, Lesotho,
            Lithuania, Luxembourg, Latvia, Libya,
            
            Morocco, Monaco, Moldova, Montenegro, SaintMartin, Madagascar, MarshallIslands,
            NorthMacedonia, Mali, Myanmar, Mongolia, Macao, NorthernMarianaIslands,
            Martinique, Mauritania, Montserrat, Malta, Mauritius, Maldives, Malawi,
            Mexico, Malaysia, Mozambique,
            
            Namibia, NewCaledonia, Niger, NorfolkIsland, Nigeria, Nicaragua, Netherlands,
            Norway, Nepal, Nauru, Niue, NewZealand,
            
            Oman,
            
            Panama, Peru, FrenchPolynesia, PapuaNewGuinea, Philippines, Pakistan, Poland,
            SaintPierreAndMiquelon, PitcairnIslands, PuertoRico, Palestine, Portugal,
            Palau, Paraguay,
            
            Qatar,
            
            Reunion, Romania, Serbia, Russia, Rwanda,
            
            SaudiArabia, SolomonIslands, Seychelles, Sudan, Sweden, Singapore, SaintHelena,
            Slovenia, SvalbardAndJanMayen, Slovakia, SierraLeone, SanMarino, Senegal,
            Somalia, Suriname, SouthSudan, SaoTomeAndPrincipe, ElSalvador, SintMaarten,
            Syria, Eswatini,
            
            TurksAndCaicosIslands, Chad, FrenchSouthernTerritories, Togo, Thailand,
            Tajikistan, Tokelau, TimorLeste, Turkmenistan, Tunisia, Tonga, Turkey,
            TrinidadAndTobago, Tuvalu, Taiwan, Tanzania,
            
            Ukraine, Uganda, UnitedStatesMinorOutlyingIslands, UnitedStates, Uruguay,
            Uzbekistan,
            
            HolySee, SaintVincentAndTheGrenadines, Venezuela, BritishVirginIslands,
            USVirginIslands, Vietnam, Vanuatu,
            
            WallisAndFutuna, Samoa,
            
            Yemen, Mayotte,
            
            SouthAfrica, Zambia, Zimbabwe,
            ];

        private static readonly long count = codeSet.Count;

        /// <inheritdoc/>
        public IEqualityComparer<CountryCode> Comparer => EqualityComparer<CountryCode>.Default;

        /// <inheritdoc/>
        public Task<bool> AnyAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(true);

        /// <inheritdoc/>
        public Task<bool> ContainsAsync(CountryCode item, CancellationToken cancellationToken = default)
            => Task.FromResult(codeSet.Contains(item));

        /// <inheritdoc/>
        public Task<long> CountAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(count);

        /// <inheritdoc/>
        public IAsyncEnumerator<CountryCode> GetAsyncEnumerator(CancellationToken cancellationToken = default)
            => EnumerateAsync(cancellationToken).GetAsyncEnumerator(cancellationToken);

        private static async IAsyncEnumerable<CountryCode> EnumerateAsync([EnumeratorCancellation] CancellationToken cancellationToken)
        {
            await Task.CompletedTask.ConfigureAwait(false);

            foreach (var code in codeSet)
            {
                cancellationToken.ThrowIfCancellationRequested();
                yield return code;
            }
        }
    }
}
