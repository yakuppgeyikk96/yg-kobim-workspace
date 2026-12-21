namespace YGKobim.Infrastructure.Persistence.Seed;

/// <summary>
/// Ids are permanent: businesses reference them, so never change or reuse one.
/// A child's id is its parent's id followed by a two-digit number (1 -> 101, 102, ...).
/// </summary>
internal static class CategorySeed
{
    public static readonly object[] Data =
    [
        Root(1, "Güzellik & Bakım", "guzellik-ve-bakim"),
        Child(101, 1, "Kadın Kuaförü", "kadin-kuaforu"),
        Child(102, 1, "Erkek Kuaförü", "erkek-kuaforu"),
        Child(103, 1, "Güzellik Salonu", "guzellik-salonu"),
        Child(104, 1, "Tırnak Salonu", "tirnak-salonu"),
        Child(105, 1, "Spa & Masaj", "spa-ve-masaj"),
        Child(106, 1, "Hamam", "hamam"),
        Child(107, 1, "Dövme & Piercing", "dovme-ve-piercing"),

        Root(2, "Sağlık", "saglik"),
        Child(201, 2, "Diş Kliniği", "dis-klinigi"),
        Child(202, 2, "Diyetisyen", "diyetisyen"),
        Child(203, 2, "Psikolog", "psikolog"),
        Child(204, 2, "Fizyoterapist", "fizyoterapist"),
        Child(205, 2, "Muayenehane", "muayenehane"),

        Root(3, "Spor & Fitness", "spor-ve-fitness"),
        Child(301, 3, "Spor Salonu", "spor-salonu"),
        Child(302, 3, "Pilates Stüdyosu", "pilates-studyosu"),
        Child(303, 3, "Yoga Stüdyosu", "yoga-studyosu"),
        Child(304, 3, "Kişisel Antrenör", "kisisel-antrenor"),
        Child(305, 3, "Halı Saha", "hali-saha"),
        Child(306, 3, "Tenis Kortu", "tenis-kortu"),

        Root(4, "Eğitim & Kurs", "egitim-ve-kurs"),
        Child(401, 4, "Özel Ders", "ozel-ders"),
        Child(402, 4, "Dil Kursu", "dil-kursu"),
        Child(403, 4, "Müzik Kursu", "muzik-kursu"),
        Child(404, 4, "Dans Kursu", "dans-kursu"),
        Child(405, 4, "Sürücü Kursu", "surucu-kursu"),

        Root(5, "Evcil Hayvan", "evcil-hayvan"),
        Child(501, 5, "Veteriner", "veteriner"),
        Child(502, 5, "Pet Kuaförü", "pet-kuaforu"),
        Child(503, 5, "Köpek Eğitmeni", "kopek-egitmeni"),

        Root(6, "Araç Bakım", "arac-bakim"),
        Child(601, 6, "Oto Servis", "oto-servis"),
        Child(602, 6, "Oto Yıkama", "oto-yikama"),
        Child(603, 6, "Lastik & Rot Balans", "lastik-ve-rot-balans"),

        Root(7, "Danışmanlık", "danismanlik"),
        Child(701, 7, "Avukat", "avukat"),
        Child(702, 7, "Mali Müşavir", "mali-musavir"),
        Child(703, 7, "Yaşam & Kariyer Koçu", "yasam-ve-kariyer-kocu"),

        Root(8, "Stüdyo & Etkinlik", "studyo-ve-etkinlik"),
        Child(801, 8, "Fotoğraf Stüdyosu", "fotograf-studyosu"),
        Child(802, 8, "Müzik Stüdyosu", "muzik-studyosu"),
        Child(803, 8, "Toplantı Salonu", "toplanti-salonu"),
        Child(804, 8, "Kaçış Oyunu", "kacis-oyunu"),
    ];

    private static object Root(int id, string name, string slug) =>
        new { Id = id, Name = name, Slug = slug, ParentId = (int?)null };

    private static object Child(int id, int parentId, string name, string slug) =>
        new { Id = id, Name = name, Slug = slug, ParentId = (int?)parentId };
}
