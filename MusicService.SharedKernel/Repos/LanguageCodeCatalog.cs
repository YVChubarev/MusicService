using System.Runtime.CompilerServices;

namespace MusicService.SharedKernel.Repos
{
    /// <summary>
    /// In-memory каталог кодов языков ISO 639-1 (183 действующих кода).
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Назначение.</b> Предоставляет полный перечень двухбуквенных кодов языков
    /// (например, <c>"ru"</c>, <c>"en"</c>) для валидации и отображения в UI.
    /// Единый справочник во всех bounded context'ах (<c>Music</c>, <c>Auth</c> и т.д.).
    /// </para>
    /// <para>
    /// <b>Стандарт.</b> ISO 639-1 содержит 184 кода; код <c>bh</c> (бихари) исключён
    /// из стандарта в 2007 году — итого 183 действующих. Устаревшие/зарезервированные
    /// коды в каталог не входят.
    /// </para>
    /// <para>
    /// <b>Статические поля.</b> Для каждого кода объявлено <c>public static readonly</c>
    /// поле с русским названием языка в XML-документации. Гарантируется единственный
    /// экземпляр на код: <see cref="Russian"/> — тот же объект, что и в перечислении.
    /// </para>
    /// <para>
    /// <b>Неизменяемость.</b> Набор кодов — часть международного стандарта, не
    /// редактируется во время работы. Реализован <see cref="IReadOnlyCatalog{T}"/>.
    /// </para>
    /// <para>
    /// <b>Потокобезопасность.</b> После инициализации экземпляр полностью иммутабелен.
    /// Регистрируется как Singleton.
    /// </para>
    /// <para>
    /// <b>Сложность.</b> <see cref="ContainsAsync"/> — O(1) за счёт
    /// <see cref="HashSet{T}"/>. <see cref="CountAsync"/> / <see cref="AnyAsync"/> — O(1).
    /// Перечисление — O(n), n = 183.
    /// </para>
    /// <para>
    /// <b>Равенство.</b> Уникальность определяется <see cref="LanguageCode"/>:
    /// <c>Equals</c>/<c>GetHashCode</c> регистронезависимы, вход нормализуется
    /// в нижний регистр. Поэтому <c>"ru"</c>, <c>"RU"</c> и <c>"rU"</c> — один элемент.
    /// </para>
    /// </remarks>
    public sealed class LanguageCodeCatalog : IReadOnlyCatalog<LanguageCode>
    {

        #region Статические поля по кодам ISO 639-1

        /// <summary>
        /// Афарский
        /// </summary>
        public static readonly LanguageCode Afar = new("aa");
        /// <summary>
        /// Абхазский
        /// </summary>
        public static readonly LanguageCode Abkhaz = new("ab");
        /// <summary>
        /// Авестийский
        /// </summary>
        public static readonly LanguageCode Avestan = new("ae");
        /// <summary>
        /// Африкаанс
        /// </summary>
        public static readonly LanguageCode Afrikaans = new("af");
        /// <summary>
        /// Акан
        /// </summary>
        public static readonly LanguageCode Akan = new("ak");
        /// <summary>
        /// Амхарский
        /// </summary>
        public static readonly LanguageCode Amharic = new("am");
        /// <summary>
        /// Арагонский
        /// </summary>
        public static readonly LanguageCode Aragonese = new("an");
        /// <summary>
        /// Арабский
        /// </summary>
        public static readonly LanguageCode Arabic = new("ar");
        /// <summary>
        /// Ассамский
        /// </summary>
        public static readonly LanguageCode Assamese = new("as");
        /// <summary>
        /// Аварский
        /// </summary>
        public static readonly LanguageCode Avaric = new("av");
        /// <summary>
        /// Аймара
        /// </summary>
        public static readonly LanguageCode Aymara = new("ay");
        /// <summary>
        /// Азербайджанский
        /// </summary>
        public static readonly LanguageCode Azerbaijani = new("az");
        /// <summary>
        /// Башкирский
        /// </summary>
        public static readonly LanguageCode Bashkir = new("ba");
        /// <summary>
        /// Белорусский
        /// </summary>
        public static readonly LanguageCode Belarusian = new("be");
        /// <summary>
        /// Болгарский
        /// </summary>
        public static readonly LanguageCode Bulgarian = new("bg");
        /// <summary>
        /// Бислама
        /// </summary>
        public static readonly LanguageCode Bislama = new("bi");
        /// <summary>
        /// Бамбара
        /// </summary>
        public static readonly LanguageCode Bambara = new("bm");
        /// <summary>
        /// Бенгальский
        /// </summary>
        public static readonly LanguageCode Bengali = new("bn");
        /// <summary>
        /// Тибетский
        /// </summary>
        public static readonly LanguageCode Tibetan = new("bo");
        /// <summary>
        /// Бретонский
        /// </summary>
        public static readonly LanguageCode Breton = new("br");
        /// <summary>
        /// Боснийский
        /// </summary>
        public static readonly LanguageCode Bosnian = new("bs");
        /// <summary>
        /// Каталанский
        /// </summary>
        public static readonly LanguageCode Catalan = new("ca");
        /// <summary>
        /// Чеченский
        /// </summary>
        public static readonly LanguageCode Chechen = new("ce");
        /// <summary>
        /// Чаморро
        /// </summary>
        public static readonly LanguageCode Chamorro = new("ch");
        /// <summary>
        /// Корсиканский
        /// </summary>
        public static readonly LanguageCode Corsican = new("co");
        /// <summary>
        /// Кри
        /// </summary>
        public static readonly LanguageCode Cree = new("cr");
        /// <summary>
        /// Чешский
        /// </summary>
        public static readonly LanguageCode Czech = new("cs");
        /// <summary>
        /// Церковнославянский
        /// </summary>
        public static readonly LanguageCode ChurchSlavonic = new("cu");
        /// <summary>
        /// Чувашский
        /// </summary>
        public static readonly LanguageCode Chuvash = new("cv");
        /// <summary>
        /// Валлийский
        /// </summary>
        public static readonly LanguageCode Welsh = new("cy");
        /// <summary>
        /// Датский
        /// </summary>
        public static readonly LanguageCode Danish = new("da");
        /// <summary>
        /// Немецкий
        /// </summary>
        public static readonly LanguageCode German = new("de");
        /// <summary>
        /// Мальдивский (дивехи)
        /// </summary>
        public static readonly LanguageCode Divehi = new("dv");
        /// <summary>
        /// Дзонг-кэ
        /// </summary>
        public static readonly LanguageCode Dzongkha = new("dz");
        /// <summary>
        /// Эве
        /// </summary>
        public static readonly LanguageCode Ewe = new("ee");
        /// <summary>
        /// Греческий
        /// </summary>
        public static readonly LanguageCode Greek = new("el");
        /// <summary>
        /// Английский
        /// </summary>
        public static readonly LanguageCode English = new("en");
        /// <summary>
        /// Эсперанто
        /// </summary>
        public static readonly LanguageCode Esperanto = new("eo");
        /// <summary>
        /// Испанский
        /// </summary>
        public static readonly LanguageCode Spanish = new("es");
        /// <summary>
        /// Эстонский
        /// </summary>
        public static readonly LanguageCode Estonian = new("et");
        /// <summary>
        /// Баскский
        /// </summary>
        public static readonly LanguageCode Basque = new("eu");
        /// <summary>
        /// Персидский
        /// </summary>
        public static readonly LanguageCode Persian = new("fa");
        /// <summary>
        /// Фула
        /// </summary>
        public static readonly LanguageCode Fula = new("ff");
        /// <summary>
        /// Финский
        /// </summary>
        public static readonly LanguageCode Finnish = new("fi");
        /// <summary>
        /// Фиджийский
        /// </summary>
        public static readonly LanguageCode Fijian = new("fj");
        /// <summary>
        /// Фарерский
        /// </summary>
        public static readonly LanguageCode Faroese = new("fo");
        /// <summary>
        /// Французский
        /// </summary>
        public static readonly LanguageCode French = new("fr");
        /// <summary>
        /// Западнофризский
        /// </summary>
        public static readonly LanguageCode WesternFrisian = new("fy");
        /// <summary>
        /// Ирландский
        /// </summary>
        public static readonly LanguageCode Irish = new("ga");
        /// <summary>
        /// Гэльский (шотландский)
        /// </summary>
        public static readonly LanguageCode ScottishGaelic = new("gd");
        /// <summary>
        /// Галисийский
        /// </summary>
        public static readonly LanguageCode Galician = new("gl");
        /// <summary>
        /// Гуарани
        /// </summary>
        public static readonly LanguageCode Guarani = new("gn");
        /// <summary>
        /// Гуджарати
        /// </summary>
        public static readonly LanguageCode Gujarati = new("gu");
        /// <summary>
        /// Мэнский
        /// </summary>
        public static readonly LanguageCode Manx = new("gv");
        /// <summary>
        /// Хауса
        /// </summary>
        public static readonly LanguageCode Hausa = new("ha");
        /// <summary>
        /// Иврит
        /// </summary>
        public static readonly LanguageCode Hebrew = new("he");
        /// <summary>
        /// Хинди
        /// </summary>
        public static readonly LanguageCode Hindi = new("hi");
        /// <summary>
        /// Хиримоту
        /// </summary>
        public static readonly LanguageCode HiriMotu = new("ho");
        /// <summary>
        /// Хорватский
        /// </summary>
        public static readonly LanguageCode Croatian = new("hr");
        /// <summary>
        /// Гаитянский креольский
        /// </summary>
        public static readonly LanguageCode Haitian = new("ht");
        /// <summary>
        /// Венгерский
        /// </summary>
        public static readonly LanguageCode Hungarian = new("hu");
        /// <summary>
        /// Армянский
        /// </summary>
        public static readonly LanguageCode Armenian = new("hy");
        /// <summary>
        /// Гереро
        /// </summary>
        public static readonly LanguageCode Herero = new("hz");
        /// <summary>
        /// Интерлингва
        /// </summary>
        public static readonly LanguageCode Interlingua = new("ia");
        /// <summary>
        /// Индонезийский
        /// </summary>
        public static readonly LanguageCode Indonesian = new("id");
        /// <summary>
        /// Интерлингве
        /// </summary>
        public static readonly LanguageCode Interlingue = new("ie");
        /// <summary>
        /// Игбо
        /// </summary>
        public static readonly LanguageCode Igbo = new("ig");
        /// <summary>
        /// Носу (сычуаньский йи)
        /// </summary>
        public static readonly LanguageCode SichuanYi = new("ii");
        /// <summary>
        /// Инупиак
        /// </summary>
        public static readonly LanguageCode Inupiaq = new("ik");
        /// <summary>
        /// Идо
        /// </summary>
        public static readonly LanguageCode Ido = new("io");
        /// <summary>
        /// Исландский
        /// </summary>
        public static readonly LanguageCode Icelandic = new("is");
        /// <summary>
        /// Итальянский
        /// </summary>
        public static readonly LanguageCode Italian = new("it");
        /// <summary>
        /// Инуктитут
        /// </summary>
        public static readonly LanguageCode Inuktitut = new("iu");
        /// <summary>
        /// Японский
        /// </summary>
        public static readonly LanguageCode Japanese = new("ja");
        /// <summary>
        /// Яванский
        /// </summary>
        public static readonly LanguageCode Javanese = new("jv");
        /// <summary>
        /// Грузинский
        /// </summary>
        public static readonly LanguageCode Georgian = new("ka");
        /// <summary>
        /// Конго
        /// </summary>
        public static readonly LanguageCode Kongo = new("kg");
        /// <summary>
        /// Кикуйю
        /// </summary>
        public static readonly LanguageCode Kikuyu = new("ki");
        /// <summary>
        /// Кванъяма
        /// </summary>
        public static readonly LanguageCode Kuanyama = new("kj");
        /// <summary>
        /// Казахский
        /// </summary>
        public static readonly LanguageCode Kazakh = new("kk");
        /// <summary>
        /// Гренландский
        /// </summary>
        public static readonly LanguageCode Kalaallisut = new("kl");
        /// <summary>
        /// Кхмерский
        /// </summary>
        public static readonly LanguageCode Khmer = new("km");
        /// <summary>
        /// Каннада
        /// </summary>
        public static readonly LanguageCode Kannada = new("kn");
        /// <summary>
        /// Корейский
        /// </summary>
        public static readonly LanguageCode Korean = new("ko");
        /// <summary>
        /// Канури
        /// </summary>
        public static readonly LanguageCode Kanuri = new("kr");
        /// <summary>
        /// Кашмирский
        /// </summary>
        public static readonly LanguageCode Kashmiri = new("ks");
        /// <summary>
        /// Курдский
        /// </summary>
        public static readonly LanguageCode Kurdish = new("ku");
        /// <summary>
        /// Коми
        /// </summary>
        public static readonly LanguageCode Komi = new("kv");
        /// <summary>
        /// Корнский
        /// </summary>
        public static readonly LanguageCode Cornish = new("kw");
        /// <summary>
        /// Киргизский
        /// </summary>
        public static readonly LanguageCode Kyrgyz = new("ky");
        /// <summary>
        /// Латинский
        /// </summary>
        public static readonly LanguageCode Latin = new("la");
        /// <summary>
        /// Люксембургский
        /// </summary>
        public static readonly LanguageCode Luxembourgish = new("lb");
        /// <summary>
        /// Луганда
        /// </summary>
        public static readonly LanguageCode Ganda = new("lg");
        /// <summary>
        /// Лимбургский
        /// </summary>
        public static readonly LanguageCode Limburgish = new("li");
        /// <summary>
        /// Лингала
        /// </summary>
        public static readonly LanguageCode Lingala = new("ln");
        /// <summary>
        /// Лаосский
        /// </summary>
        public static readonly LanguageCode Lao = new("lo");
        /// <summary>
        /// Литовский
        /// </summary>
        public static readonly LanguageCode Lithuanian = new("lt");
        /// <summary>
        /// Луба-катанга
        /// </summary>
        public static readonly LanguageCode LubaKatanga = new("lu");
        /// <summary>
        /// Латышский
        /// </summary>
        public static readonly LanguageCode Latvian = new("lv");
        /// <summary>
        /// Малагасийский
        /// </summary>
        public static readonly LanguageCode Malagasy = new("mg");
        /// <summary>
        /// Маршалльский
        /// </summary>
        public static readonly LanguageCode Marshallese = new("mh");
        /// <summary>
        /// Маори
        /// </summary>
        public static readonly LanguageCode Maori = new("mi");
        /// <summary>
        /// Македонский
        /// </summary>
        public static readonly LanguageCode Macedonian = new("mk");
        /// <summary>
        /// Малаялам
        /// </summary>
        public static readonly LanguageCode Malayalam = new("ml");
        /// <summary>
        /// Монгольский
        /// </summary>
        public static readonly LanguageCode Mongolian = new("mn");
        /// <summary>
        /// Маратхи
        /// </summary>
        public static readonly LanguageCode Marathi = new("mr");
        /// <summary>
        /// Малайский
        /// </summary>
        public static readonly LanguageCode Malay = new("ms");
        /// <summary>
        /// Мальтийский
        /// </summary>
        public static readonly LanguageCode Maltese = new("mt");
        /// <summary>
        /// Бирманский
        /// </summary>
        public static readonly LanguageCode Burmese = new("my");
        /// <summary>
        /// Науру
        /// </summary>
        public static readonly LanguageCode Nauru = new("na");
        /// <summary>
        /// Норвежский букмол
        /// </summary>
        public static readonly LanguageCode NorwegianBokmal = new("nb");
        /// <summary>
        /// Северный ндебеле
        /// </summary>
        public static readonly LanguageCode NorthNdebele = new("nd");
        /// <summary>
        /// Непальский
        /// </summary>
        public static readonly LanguageCode Nepali = new("ne");
        /// <summary>
        /// Ндонга
        /// </summary>
        public static readonly LanguageCode Ndonga = new("ng");
        /// <summary>
        /// Нидерландский
        /// </summary>
        public static readonly LanguageCode Dutch = new("nl");
        /// <summary>
        /// Норвежский нюнорск
        /// </summary>
        public static readonly LanguageCode NorwegianNynorsk = new("nn");
        /// <summary>
        /// Норвежский
        /// </summary>
        public static readonly LanguageCode Norwegian = new("no");
        /// <summary>
        /// Южный ндебеле
        /// </summary>
        public static readonly LanguageCode SouthNdebele = new("nr");
        /// <summary>
        /// Навахо
        /// </summary>
        public static readonly LanguageCode Navajo = new("nv");
        /// <summary>
        /// Ньянджа (чева)
        /// </summary>
        public static readonly LanguageCode Chichewa = new("ny");
        /// <summary>
        /// Окситанский
        /// </summary>
        public static readonly LanguageCode Occitan = new("oc");
        /// <summary>
        /// Оджибве
        /// </summary>
        public static readonly LanguageCode Ojibwe = new("oj");
        /// <summary>
        /// Оромо
        /// </summary>
        public static readonly LanguageCode Oromo = new("om");
        /// <summary>
        /// Ория
        /// </summary>
        public static readonly LanguageCode Odia = new("or");
        /// <summary>
        /// Осетинский
        /// </summary>
        public static readonly LanguageCode Ossetian = new("os");
        /// <summary>
        /// Панджаби
        /// </summary>
        public static readonly LanguageCode Punjabi = new("pa");
        /// <summary>
        /// Пали
        /// </summary>
        public static readonly LanguageCode Pali = new("pi");
        /// <summary>
        /// Польский
        /// </summary>
        public static readonly LanguageCode Polish = new("pl");
        /// <summary>
        /// Пушту
        /// </summary>
        public static readonly LanguageCode Pashto = new("ps");
        /// <summary>
        /// Португальский
        /// </summary>
        public static readonly LanguageCode Portuguese = new("pt");
        /// <summary>
        /// Кечуа
        /// </summary>
        public static readonly LanguageCode Quechua = new("qu");
        /// <summary>
        /// Романшский
        /// </summary>
        public static readonly LanguageCode Romansh = new("rm");
        /// <summary>
        /// Руанда (киньяруанда)
        /// </summary>
        public static readonly LanguageCode Kirundi = new("rn");
        /// <summary>
        /// Румынский
        /// </summary>
        public static readonly LanguageCode Romanian = new("ro");
        /// <summary>
        /// Русский
        /// </summary>
        public static readonly LanguageCode Russian = new("ru");
        /// <summary>
        /// Киньяруанда
        /// </summary>
        public static readonly LanguageCode Kinyarwanda = new("rw");
        /// <summary>
        /// Санскрит
        /// </summary>
        public static readonly LanguageCode Sanskrit = new("sa");
        /// <summary>
        /// Сардинский
        /// </summary>
        public static readonly LanguageCode Sardinian = new("sc");
        /// <summary>
        /// Синдхи
        /// </summary>
        public static readonly LanguageCode Sindhi = new("sd");
        /// <summary>
        /// Северносаамский
        /// </summary>
        public static readonly LanguageCode NorthernSami = new("se");
        /// <summary>
        /// Санго
        /// </summary>
        public static readonly LanguageCode Sango = new("sg");
        /// <summary>
        /// Сингальский
        /// </summary>
        public static readonly LanguageCode Sinhala = new("si");
        /// <summary>
        /// Словацкий
        /// </summary>
        public static readonly LanguageCode Slovak = new("sk");
        /// <summary>
        /// Словенский
        /// </summary>
        public static readonly LanguageCode Slovenian = new("sl");
        /// <summary>
        /// Самоанский
        /// </summary>
        public static readonly LanguageCode Samoan = new("sm");
        /// <summary>
        /// Шона
        /// </summary>
        public static readonly LanguageCode Shona = new("sn");
        /// <summary>
        /// Сомалийский
        /// </summary>
        public static readonly LanguageCode Somali = new("so");
        /// <summary>
        /// Албанский
        /// </summary>
        public static readonly LanguageCode Albanian = new("sq");
        /// <summary>
        /// Сербский
        /// </summary>
        public static readonly LanguageCode Serbian = new("sr");
        /// <summary>
        /// Свати (свази)
        /// </summary>
        public static readonly LanguageCode Swati = new("ss");
        /// <summary>
        /// Сесото
        /// </summary>
        public static readonly LanguageCode SouthernSotho = new("st");
        /// <summary>
        /// Сунданский
        /// </summary>
        public static readonly LanguageCode Sundanese = new("su");
        /// <summary>
        /// Шведский
        /// </summary>
        public static readonly LanguageCode Swedish = new("sv");
        /// <summary>
        /// Суахили
        /// </summary>
        public static readonly LanguageCode Swahili = new("sw");
        /// <summary>
        /// Тамильский
        /// </summary>
        public static readonly LanguageCode Tamil = new("ta");
        /// <summary>
        /// Телугу
        /// </summary>
        public static readonly LanguageCode Telugu = new("te");
        /// <summary>
        /// Таджикский
        /// </summary>
        public static readonly LanguageCode Tajik = new("tg");
        /// <summary>
        /// Тайский
        /// </summary>
        public static readonly LanguageCode Thai = new("th");
        /// <summary>
        /// Тигринья
        /// </summary>
        public static readonly LanguageCode Tigrinya = new("ti");
        /// <summary>
        /// Туркменский
        /// </summary>
        public static readonly LanguageCode Turkmen = new("tk");
        /// <summary>
        /// Тагальский
        /// </summary>
        public static readonly LanguageCode Tagalog = new("tl");
        /// <summary>
        /// Тсвана
        /// </summary>
        public static readonly LanguageCode Tswana = new("tn");
        /// <summary>
        /// Тонганский
        /// </summary>
        public static readonly LanguageCode Tongan = new("to");
        /// <summary>
        /// Турецкий
        /// </summary>
        public static readonly LanguageCode Turkish = new("tr");
        /// <summary>
        /// Тсонга
        /// </summary>
        public static readonly LanguageCode Tsonga = new("ts");
        /// <summary>
        /// Татарский
        /// </summary>
        public static readonly LanguageCode Tatar = new("tt");
        /// <summary>
        /// Тви
        /// </summary>
        public static readonly LanguageCode Twi = new("tw");
        /// <summary>
        /// Таитянский
        /// </summary>
        public static readonly LanguageCode Tahitian = new("ty");
        /// <summary>
        /// Уйгурский
        /// </summary>
        public static readonly LanguageCode Uyghur = new("ug");
        /// <summary>
        /// Украинский
        /// </summary>
        public static readonly LanguageCode Ukrainian = new("uk");
        /// <summary>
        /// Урду
        /// </summary>
        public static readonly LanguageCode Urdu = new("ur");
        /// <summary>
        /// Узбекский
        /// </summary>
        public static readonly LanguageCode Uzbek = new("uz");
        /// <summary>
        /// Венда
        /// </summary>
        public static readonly LanguageCode Venda = new("ve");
        /// <summary>
        /// Вьетнамский
        /// </summary>
        public static readonly LanguageCode Vietnamese = new("vi");
        /// <summary>
        /// Волапюк
        /// </summary>
        public static readonly LanguageCode Volapuk = new("vo");
        /// <summary>
        /// Валлонский
        /// </summary>
        public static readonly LanguageCode Walloon = new("wa");
        /// <summary>
        /// Волоф
        /// </summary>
        public static readonly LanguageCode Wolof = new("wo");
        /// <summary>
        /// Коса
        /// </summary>
        public static readonly LanguageCode Xhosa = new("xh");
        /// <summary>
        /// Идиш
        /// </summary>
        public static readonly LanguageCode Yiddish = new("yi");
        /// <summary>
        /// Йоруба
        /// </summary>
        public static readonly LanguageCode Yoruba = new("yo");
        /// <summary>
        /// Чжуанский
        /// </summary>
        public static readonly LanguageCode Zhuang = new("za");
        /// <summary>
        /// Китайский
        /// </summary>
        public static readonly LanguageCode Chinese = new("zh");
        /// <summary>
        /// Зулу
        /// </summary>
        public static readonly LanguageCode Zulu = new("zu");

        #endregion

        private static readonly HashSet<LanguageCode> codeSet =
         [
             
             Afar, Abkhaz, Avestan, Afrikaans, Akan, Amharic, Aragonese, Arabic, Assamese,
            Avaric, Aymara, Azerbaijani,
                
            Bashkir, Belarusian, Bulgarian, Bislama, Bambara, Bengali, Tibetan, Breton, Bosnian,
                
            Catalan, Chechen, Chamorro, Corsican, Cree, Czech, ChurchSlavonic, Chuvash, Welsh,
                
            Danish, German, Divehi, Dzongkha,
                
            Ewe, Greek, English, Esperanto, Spanish, Estonian, Basque,
                
            Persian, Fula, Finnish, Fijian, Faroese, French, WesternFrisian,
                
            Irish, ScottishGaelic, Galician, Guarani, Gujarati, Manx,
                
            Hausa, Hebrew, Hindi, HiriMotu, Croatian, Haitian, Hungarian, Armenian, Herero,
                
            Interlingua, Indonesian, Interlingue, Igbo, SichuanYi, Inupiaq, Ido, Icelandic,
            Italian, Inuktitut,
                
            Japanese, Javanese,
                
            Georgian, Kongo, Kikuyu, Kuanyama, Kazakh, Kalaallisut, Khmer, Kannada, Korean,
            Kanuri, Kashmiri, Kurdish, Komi, Cornish, Kyrgyz,
                
            Latin, Luxembourgish, Ganda, Limburgish, Lingala, Lao, Lithuanian, LubaKatanga, Latvian,
                
            Malagasy, Marshallese, Maori, Macedonian, Malayalam, Mongolian, Marathi, Malay,
            Maltese, Burmese,
                
            Nauru, NorwegianBokmal, NorthNdebele, Nepali, Ndonga, Dutch, NorwegianNynorsk,
            Norwegian, SouthNdebele, Navajo, Chichewa,
                
            Occitan, Ojibwe, Oromo, Odia, Ossetian,
                
            Punjabi, Pali, Polish, Pashto, Portuguese,
                
            Quechua,
                
            Romansh, Kirundi, Romanian, Russian, Kinyarwanda,
                
            Sanskrit, Sardinian, Sindhi, NorthernSami, Sango, Sinhala, Slovak, Slovenian,
            Samoan, Shona, Somali, Albanian, Serbian, Swati, SouthernSotho, Sundanese,
            Swedish, Swahili,
                
            Tamil, Telugu, Tajik, Thai, Tigrinya, Turkmen, Tagalog, Tswana, Tongan, Turkish,
            Tsonga, Tatar, Twi, Tahitian,
                
            Uyghur, Ukrainian, Urdu, Uzbek,
                
            Venda, Vietnamese, Volapuk,
                
            Walloon, Wolof,
                
            Xhosa,
                
            Yiddish, Yoruba,
                
            Zhuang, Chinese, Zulu,
        ];

        private static readonly long count = codeSet.Count;

        /// <inheritdoc/>
        public IEqualityComparer<LanguageCode> Comparer => EqualityComparer<LanguageCode>.Default;

        /// <inheritdoc/>
        public Task<bool> AnyAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(true);

        /// <inheritdoc/>
        public Task<bool> ContainsAsync(LanguageCode item, CancellationToken cancellationToken = default)
            => Task.FromResult(codeSet.Contains(item));

        /// <inheritdoc/>
        public Task<long> CountAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(count);

        /// <inheritdoc/>
        public IAsyncEnumerator<LanguageCode> GetAsyncEnumerator(CancellationToken cancellationToken = default)
            => EnumerateAsync(cancellationToken).GetAsyncEnumerator(cancellationToken);

        private static async IAsyncEnumerable<LanguageCode> EnumerateAsync([EnumeratorCancellation] CancellationToken cancellationToken)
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
