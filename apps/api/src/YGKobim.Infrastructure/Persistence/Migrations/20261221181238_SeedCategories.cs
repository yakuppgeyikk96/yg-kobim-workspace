using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace YGKobim.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "id", "name", "parent_id", "slug" },
                values: new object[,]
                {
                    { 1, "Güzellik & Bakım", null, "guzellik-ve-bakim" },
                    { 2, "Sağlık", null, "saglik" },
                    { 3, "Spor & Fitness", null, "spor-ve-fitness" },
                    { 4, "Eğitim & Kurs", null, "egitim-ve-kurs" },
                    { 5, "Evcil Hayvan", null, "evcil-hayvan" },
                    { 6, "Araç Bakım", null, "arac-bakim" },
                    { 7, "Danışmanlık", null, "danismanlik" },
                    { 8, "Stüdyo & Etkinlik", null, "studyo-ve-etkinlik" },
                    { 101, "Kadın Kuaförü", 1, "kadin-kuaforu" },
                    { 102, "Erkek Kuaförü", 1, "erkek-kuaforu" },
                    { 103, "Güzellik Salonu", 1, "guzellik-salonu" },
                    { 104, "Tırnak Salonu", 1, "tirnak-salonu" },
                    { 105, "Spa & Masaj", 1, "spa-ve-masaj" },
                    { 106, "Hamam", 1, "hamam" },
                    { 107, "Dövme & Piercing", 1, "dovme-ve-piercing" },
                    { 201, "Diş Kliniği", 2, "dis-klinigi" },
                    { 202, "Diyetisyen", 2, "diyetisyen" },
                    { 203, "Psikolog", 2, "psikolog" },
                    { 204, "Fizyoterapist", 2, "fizyoterapist" },
                    { 205, "Muayenehane", 2, "muayenehane" },
                    { 301, "Spor Salonu", 3, "spor-salonu" },
                    { 302, "Pilates Stüdyosu", 3, "pilates-studyosu" },
                    { 303, "Yoga Stüdyosu", 3, "yoga-studyosu" },
                    { 304, "Kişisel Antrenör", 3, "kisisel-antrenor" },
                    { 305, "Halı Saha", 3, "hali-saha" },
                    { 306, "Tenis Kortu", 3, "tenis-kortu" },
                    { 401, "Özel Ders", 4, "ozel-ders" },
                    { 402, "Dil Kursu", 4, "dil-kursu" },
                    { 403, "Müzik Kursu", 4, "muzik-kursu" },
                    { 404, "Dans Kursu", 4, "dans-kursu" },
                    { 405, "Sürücü Kursu", 4, "surucu-kursu" },
                    { 501, "Veteriner", 5, "veteriner" },
                    { 502, "Pet Kuaförü", 5, "pet-kuaforu" },
                    { 503, "Köpek Eğitmeni", 5, "kopek-egitmeni" },
                    { 601, "Oto Servis", 6, "oto-servis" },
                    { 602, "Oto Yıkama", 6, "oto-yikama" },
                    { 603, "Lastik & Rot Balans", 6, "lastik-ve-rot-balans" },
                    { 701, "Avukat", 7, "avukat" },
                    { 702, "Mali Müşavir", 7, "mali-musavir" },
                    { 703, "Yaşam & Kariyer Koçu", 7, "yasam-ve-kariyer-kocu" },
                    { 801, "Fotoğraf Stüdyosu", 8, "fotograf-studyosu" },
                    { 802, "Müzik Stüdyosu", 8, "muzik-studyosu" },
                    { 803, "Toplantı Salonu", 8, "toplanti-salonu" },
                    { 804, "Kaçış Oyunu", 8, "kacis-oyunu" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 204);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 205);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 301);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 302);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 303);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 304);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 305);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 306);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 401);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 402);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 403);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 404);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 405);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 501);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 502);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 503);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 601);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 602);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 603);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 701);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 702);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 703);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 801);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 802);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 803);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 804);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "id",
                keyValue: 8);
        }
    }
}
