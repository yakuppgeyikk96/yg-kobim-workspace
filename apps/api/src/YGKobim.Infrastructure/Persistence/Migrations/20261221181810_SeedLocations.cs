using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace YGKobim.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedLocations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "cities",
                columns: new[] { "id", "name", "slug" },
                values: new object[,]
                {
                    { 1, "Adana", "adana" },
                    { 2, "Adıyaman", "adiyaman" },
                    { 3, "Afyonkarahisar", "afyonkarahisar" },
                    { 4, "Ağrı", "agri" },
                    { 5, "Amasya", "amasya" },
                    { 6, "Ankara", "ankara" },
                    { 7, "Antalya", "antalya" },
                    { 8, "Artvin", "artvin" },
                    { 9, "Aydın", "aydin" },
                    { 10, "Balıkesir", "balikesir" },
                    { 11, "Bilecik", "bilecik" },
                    { 12, "Bingöl", "bingol" },
                    { 13, "Bitlis", "bitlis" },
                    { 14, "Bolu", "bolu" },
                    { 15, "Burdur", "burdur" },
                    { 16, "Bursa", "bursa" },
                    { 17, "Çanakkale", "canakkale" },
                    { 18, "Çankırı", "cankiri" },
                    { 19, "Çorum", "corum" },
                    { 20, "Denizli", "denizli" },
                    { 21, "Diyarbakır", "diyarbakir" },
                    { 22, "Edirne", "edirne" },
                    { 23, "Elazığ", "elazig" },
                    { 24, "Erzincan", "erzincan" },
                    { 25, "Erzurum", "erzurum" },
                    { 26, "Eskişehir", "eskisehir" },
                    { 27, "Gaziantep", "gaziantep" },
                    { 28, "Giresun", "giresun" },
                    { 29, "Gümüşhane", "gumushane" },
                    { 30, "Hakkari", "hakkari" },
                    { 31, "Hatay", "hatay" },
                    { 32, "Isparta", "isparta" },
                    { 33, "Mersin", "mersin" },
                    { 34, "İstanbul", "istanbul" },
                    { 35, "İzmir", "izmir" },
                    { 36, "Kars", "kars" },
                    { 37, "Kastamonu", "kastamonu" },
                    { 38, "Kayseri", "kayseri" },
                    { 39, "Kırklareli", "kirklareli" },
                    { 40, "Kırşehir", "kirsehir" },
                    { 41, "Kocaeli", "kocaeli" },
                    { 42, "Konya", "konya" },
                    { 43, "Kütahya", "kutahya" },
                    { 44, "Malatya", "malatya" },
                    { 45, "Manisa", "manisa" },
                    { 46, "Kahramanmaraş", "kahramanmaras" },
                    { 47, "Mardin", "mardin" },
                    { 48, "Muğla", "mugla" },
                    { 49, "Muş", "mus" },
                    { 50, "Nevşehir", "nevsehir" },
                    { 51, "Niğde", "nigde" },
                    { 52, "Ordu", "ordu" },
                    { 53, "Rize", "rize" },
                    { 54, "Sakarya", "sakarya" },
                    { 55, "Samsun", "samsun" },
                    { 56, "Siirt", "siirt" },
                    { 57, "Sinop", "sinop" },
                    { 58, "Sivas", "sivas" },
                    { 59, "Tekirdağ", "tekirdag" },
                    { 60, "Tokat", "tokat" },
                    { 61, "Trabzon", "trabzon" },
                    { 62, "Tunceli", "tunceli" },
                    { 63, "Şanlıurfa", "sanliurfa" },
                    { 64, "Uşak", "usak" },
                    { 65, "Van", "van" },
                    { 66, "Yozgat", "yozgat" },
                    { 67, "Zonguldak", "zonguldak" },
                    { 68, "Aksaray", "aksaray" },
                    { 69, "Bayburt", "bayburt" },
                    { 70, "Karaman", "karaman" },
                    { 71, "Kırıkkale", "kirikkale" },
                    { 72, "Batman", "batman" },
                    { 73, "Şırnak", "sirnak" },
                    { 74, "Bartın", "bartin" },
                    { 75, "Ardahan", "ardahan" },
                    { 76, "Iğdır", "igdir" },
                    { 77, "Yalova", "yalova" },
                    { 78, "Karabük", "karabuk" },
                    { 79, "Kilis", "kilis" },
                    { 80, "Osmaniye", "osmaniye" },
                    { 81, "Düzce", "duzce" }
                });

            migrationBuilder.InsertData(
                table: "districts",
                columns: new[] { "id", "city_id", "name", "slug" },
                values: new object[,]
                {
                    { 1101, 37, "Abana", "abana" },
                    { 1102, 20, "Acıpayam", "acipayam" },
                    { 1103, 34, "Adalar", "adalar" },
                    { 1104, 1, "Seyhan", "seyhan" },
                    { 1105, 2, "Merkez", "merkez" },
                    { 1106, 13, "Adilcevaz", "adilcevaz" },
                    { 1107, 46, "Afşin", "afsin" },
                    { 1108, 3, "Merkez", "merkez" },
                    { 1109, 15, "Ağlasun", "aglasun" },
                    { 1110, 23, "Ağın", "agin" },
                    { 1111, 4, "Merkez", "merkez" },
                    { 1112, 13, "Ahlat", "ahlat" },
                    { 1113, 61, "Akçaabat", "akcaabat" },
                    { 1114, 44, "Akçadağ", "akcadag" },
                    { 1115, 63, "Akçakale", "akcakale" },
                    { 1116, 81, "Akçakoca", "akcakoca" },
                    { 1117, 66, "Akdağmadeni", "akdagmadeni" },
                    { 1118, 45, "Akhisar", "akhisar" },
                    { 1119, 52, "Akkuş", "akkus" },
                    { 1120, 68, "Merkez", "merkez" },
                    { 1121, 7, "Akseki", "akseki" },
                    { 1122, 42, "Akşehir", "aksehir" },
                    { 1123, 54, "Akyazı", "akyazi" },
                    { 1124, 19, "Alaca", "alaca" },
                    { 1125, 55, "Alaçam", "alacam" },
                    { 1126, 7, "Alanya", "alanya" },
                    { 1127, 45, "Alaşehir", "alasehir" },
                    { 1128, 35, "Aliağa", "aliaga" },
                    { 1129, 60, "Almus", "almus" },
                    { 1130, 6, "Altındağ", "altindag" },
                    { 1131, 31, "Altınözü", "altinozu" },
                    { 1132, 43, "Altıntaş", "altintas" },
                    { 1133, 28, "Alucra", "alucra" },
                    { 1134, 5, "Merkez", "merkez" },
                    { 1135, 33, "Anamur", "anamur" },
                    { 1136, 46, "Andırın", "andirin" },
                    { 1139, 27, "Araban", "araban" },
                    { 1140, 37, "Araç", "arac" },
                    { 1141, 61, "Araklı", "arakli" },
                    { 1142, 76, "Aralık", "aralik" },
                    { 1143, 44, "Arapgir", "arapgir" },
                    { 1144, 75, "Merkez", "merkez" },
                    { 1145, 8, "Ardanuç", "ardanuc" },
                    { 1146, 53, "Ardeşen", "ardesen" },
                    { 1147, 8, "Arhavi", "arhavi" },
                    { 1148, 44, "Arguvan", "arguvan" },
                    { 1149, 36, "Arpaçay", "arpacay" },
                    { 1150, 61, "Arsin", "arsin" },
                    { 1151, 60, "Artova", "artova" },
                    { 1152, 8, "Merkez", "merkez" },
                    { 1153, 25, "Aşkale", "askale" },
                    { 1154, 32, "Atabey", "atabey" },
                    { 1155, 50, "Avanos", "avanos" },
                    { 1156, 57, "Ayancık", "ayancik" },
                    { 1157, 6, "Ayaş", "ayas" },
                    { 1158, 52, "Aybastı", "aybasti" },
                    { 1160, 17, "Ayvacık", "ayvacik" },
                    { 1161, 10, "Ayvalık", "ayvalik" },
                    { 1162, 37, "Azdavay", "azdavay" },
                    { 1163, 39, "Babaeski", "babaeski" },
                    { 1164, 55, "Bafra", "bafra" },
                    { 1165, 80, "Bahçe", "bahce" },
                    { 1166, 34, "Bakırköy", "bakirkoy" },
                    { 1167, 6, "Bala", "bala" },
                    { 1169, 10, "Balya", "balya" },
                    { 1170, 64, "Banaz", "banaz" },
                    { 1171, 10, "Bandırma", "bandirma" },
                    { 1172, 74, "Merkez", "merkez" },
                    { 1173, 23, "Baskil", "baskil" },
                    { 1174, 72, "Merkez", "merkez" },
                    { 1175, 65, "Başkale", "baskale" },
                    { 1176, 69, "Merkez", "merkez" },
                    { 1177, 19, "Bayat", "bayat" },
                    { 1178, 35, "Bayındır", "bayindir" },
                    { 1179, 56, "Baykan", "baykan" },
                    { 1180, 17, "Bayramiç", "bayramic" },
                    { 1181, 35, "Bergama", "bergama" },
                    { 1182, 2, "Besni", "besni" },
                    { 1183, 34, "Beşiktaş", "besiktas" },
                    { 1184, 72, "Beşiri", "besiri" },
                    { 1185, 34, "Beykoz", "beykoz" },
                    { 1186, 34, "Beyoğlu", "beyoglu" },
                    { 1187, 6, "Beypazarı", "beypazari" },
                    { 1188, 42, "Beyşehir", "beysehir" },
                    { 1189, 73, "Beytüşşebap", "beytussebap" },
                    { 1190, 17, "Biga", "biga" },
                    { 1191, 10, "Bigadiç", "bigadic" },
                    { 1192, 11, "Merkez", "merkez" },
                    { 1193, 12, "Merkez", "merkez" },
                    { 1194, 63, "Birecik", "birecik" },
                    { 1195, 21, "Bismil", "bismil" },
                    { 1196, 13, "Merkez", "merkez" },
                    { 1197, 48, "Bodrum", "bodrum" },
                    { 1198, 66, "Boğazlıyan", "bogazliyan" },
                    { 1199, 14, "Merkez", "merkez" },
                    { 1200, 3, "Bolvadin", "bolvadin" },
                    { 1201, 51, "Bor", "bor" },
                    { 1202, 8, "Borçka", "borcka" },
                    { 1203, 35, "Bornova", "bornova" },
                    { 1204, 57, "Boyabat", "boyabat" },
                    { 1205, 17, "Bozcaada", "bozcaada" },
                    { 1206, 9, "Bozdoğan", "bozdogan" },
                    { 1207, 42, "Bozkır", "bozkir" },
                    { 1208, 37, "Bozkurt", "bozkurt" },
                    { 1209, 63, "Bozova", "bozova" },
                    { 1210, 11, "Bozüyük", "bozuyuk" },
                    { 1211, 15, "Bucak", "bucak" },
                    { 1212, 28, "Bulancak", "bulancak" },
                    { 1213, 49, "Bulanık", "bulanik" },
                    { 1214, 20, "Buldan", "buldan" },
                    { 1215, 15, "Merkez", "merkez" },
                    { 1216, 10, "Burhaniye", "burhaniye" },
                    { 1218, 38, "Bünyan", "bunyan" },
                    { 1219, 1, "Ceyhan", "ceyhan" },
                    { 1220, 63, "Ceylanpınar", "ceylanpinar" },
                    { 1221, 37, "Cide", "cide" },
                    { 1222, 42, "Cihanbeyli", "cihanbeyli" },
                    { 1223, 73, "Cizre", "cizre" },
                    { 1224, 20, "Çal", "cal" },
                    { 1225, 51, "Çamardı", "camardi" },
                    { 1226, 20, "Çameli", "cameli" },
                    { 1227, 6, "Çamlıdere", "camlidere" },
                    { 1228, 53, "Çamlıhemşin", "camlihemsin" },
                    { 1229, 17, "Çan", "can" },
                    { 1230, 17, "Merkez", "merkez" },
                    { 1231, 6, "Çankaya", "cankaya" },
                    { 1232, 18, "Merkez", "merkez" },
                    { 1233, 20, "Çardak", "cardak" },
                    { 1234, 55, "Çarşamba", "carsamba" },
                    { 1235, 25, "Çat", "cat" },
                    { 1236, 65, "Çatak", "catak" },
                    { 1237, 34, "Çatalca", "catalca" },
                    { 1238, 37, "Çatalzeytin", "catalzeytin" },
                    { 1239, 3, "Çay", "cay" },
                    { 1240, 67, "Çaycuma", "caycuma" },
                    { 1241, 53, "Çayeli", "cayeli" },
                    { 1242, 66, "Çayıralan", "cayiralan" },
                    { 1243, 24, "Çayırlı", "cayirli" },
                    { 1244, 61, "Çaykara", "caykara" },
                    { 1245, 66, "Çekerek", "cekerek" },
                    { 1246, 2, "Çelikhan", "celikhan" },
                    { 1247, 62, "Çemişgezek", "cemisgezek" },
                    { 1248, 18, "Çerkeş", "cerkes" },
                    { 1249, 21, "Çermik", "cermik" },
                    { 1250, 59, "Çerkezköy", "cerkezkoy" },
                    { 1251, 35, "Çeşme", "cesme" },
                    { 1252, 75, "Çıldır", "cildir" },
                    { 1253, 21, "Çınar", "cinar" },
                    { 1254, 40, "Çiçekdağı", "cicekdagi" },
                    { 1255, 26, "Çifteler", "cifteler" },
                    { 1256, 9, "Çine", "cine" },
                    { 1257, 20, "Çivril", "civril" },
                    { 1258, 59, "Çorlu", "corlu" },
                    { 1259, 19, "Merkez", "merkez" },
                    { 1260, 6, "Çubuk", "cubuk" },
                    { 1261, 30, "Çukurca", "cukurca" },
                    { 1262, 42, "Çumra", "cumra" },
                    { 1263, 21, "Çüngüş", "cungus" },
                    { 1264, 37, "Daday", "daday" },
                    { 1265, 44, "Darende", "darende" },
                    { 1266, 48, "Datça", "datca" },
                    { 1267, 3, "Dazkırı", "dazkiri" },
                    { 1268, 71, "Delice", "delice" },
                    { 1269, 45, "Demirci", "demirci" },
                    { 1270, 39, "Demirköy", "demirkoy" },
                    { 1272, 28, "Dereli", "dereli" },
                    { 1273, 47, "Derik", "derik" },
                    { 1274, 50, "Derinkuyu", "derinkuyu" },
                    { 1275, 38, "Develi", "develi" },
                    { 1276, 67, "Devrek", "devrek" },
                    { 1277, 37, "Devrekani", "devrekani" },
                    { 1278, 21, "Dicle", "dicle" },
                    { 1279, 36, "Digor", "digor" },
                    { 1280, 35, "Dikili", "dikili" },
                    { 1281, 3, "Dinar", "dinar" },
                    { 1282, 58, "Divriği", "divrigi" },
                    { 1283, 4, "Diyadin", "diyadin" },
                    { 1285, 42, "Doğanhisar", "doganhisar" },
                    { 1286, 44, "Doğanşehir", "dogansehir" },
                    { 1287, 4, "Doğubayazıt", "dogubayazit" },
                    { 1288, 43, "Domaniç", "domanic" },
                    { 1289, 31, "Dörtyol", "dortyol" },
                    { 1290, 57, "Durağan", "duragan" },
                    { 1291, 10, "Dursunbey", "dursunbey" },
                    { 1292, 81, "Merkez", "merkez" },
                    { 1293, 17, "Eceabat", "eceabat" },
                    { 1294, 10, "Edremit", "edremit" },
                    { 1295, 22, "Merkez", "merkez" },
                    { 1296, 78, "Eflani", "eflani" },
                    { 1297, 32, "Eğirdir", "egirdir" },
                    { 1298, 23, "Merkez", "merkez" },
                    { 1299, 46, "Elbistan", "elbistan" },
                    { 1300, 18, "Eldivan", "eldivan" },
                    { 1301, 4, "Eleşkirt", "eleskirt" },
                    { 1302, 6, "Elmadağ", "elmadag" },
                    { 1303, 7, "Elmalı", "elmali" },
                    { 1304, 43, "Emet", "emet" },
                    { 1306, 3, "Emirdağ", "emirdag" },
                    { 1307, 22, "Enez", "enez" },
                    { 1308, 60, "Erbaa", "erbaa" },
                    { 1309, 65, "Erciş", "ercis" },
                    { 1310, 10, "Erdek", "erdek" },
                    { 1311, 33, "Erdemli", "erdemli" },
                    { 1312, 42, "Ereğli", "eregli" },
                    { 1313, 67, "Ereğli", "eregli" },
                    { 1314, 57, "Erfelek", "erfelek" },
                    { 1315, 21, "Ergani", "ergani" },
                    { 1316, 70, "Ermenek", "ermenek" },
                    { 1317, 56, "Eruh", "eruh" },
                    { 1318, 24, "Merkez", "merkez" },
                    { 1320, 28, "Espiye", "espiye" },
                    { 1321, 78, "Eskipazar", "eskipazar" },
                    { 1323, 64, "Eşme", "esme" },
                    { 1324, 28, "Eynesil", "eynesil" },
                    { 1325, 34, "Eyüpsultan", "eyupsultan" },
                    { 1326, 17, "Ezine", "ezine" },
                    { 1327, 34, "Fatih", "fatih" },
                    { 1328, 52, "Fatsa", "fatsa" },
                    { 1329, 1, "Feke", "feke" },
                    { 1330, 38, "Felahiye", "felahiye" },
                    { 1331, 48, "Fethiye", "fethiye" },
                    { 1332, 53, "Fındıklı", "findikli" },
                    { 1333, 7, "Finike", "finike" },
                    { 1334, 35, "Foça", "foca" },
                    { 1336, 34, "Gaziosmanpaşa", "gaziosmanpasa" },
                    { 1337, 7, "Gazipaşa", "gazipasa" },
                    { 1338, 41, "Gebze", "gebze" },
                    { 1339, 43, "Gediz", "gediz" },
                    { 1340, 17, "Gelibolu", "gelibolu" },
                    { 1341, 32, "Gelendost", "gelendost" },
                    { 1342, 58, "Gemerek", "gemerek" },
                    { 1343, 16, "Gemlik", "gemlik" },
                    { 1344, 12, "Genç", "genc" },
                    { 1345, 72, "Gercüş", "gercus" },
                    { 1346, 14, "Gerede", "gerede" },
                    { 1347, 2, "Gerger", "gerger" },
                    { 1348, 9, "Germencik", "germencik" },
                    { 1349, 57, "Gerze", "gerze" },
                    { 1350, 65, "Gevaş", "gevas" },
                    { 1351, 54, "Geyve", "geyve" },
                    { 1352, 28, "Merkez", "merkez" },
                    { 1353, 46, "Göksun", "goksun" },
                    { 1354, 2, "Gölbaşı", "golbasi" },
                    { 1355, 41, "Gölcük", "golcuk" },
                    { 1356, 75, "Göle", "gole" },
                    { 1357, 15, "Gölhisar", "golhisar" },
                    { 1358, 52, "Gölköy", "golkoy" },
                    { 1359, 11, "Gölpazarı", "golpazari" },
                    { 1360, 10, "Gönen", "gonen" },
                    { 1361, 28, "Görele", "gorele" },
                    { 1362, 45, "Gördes", "gordes" },
                    { 1363, 5, "Göynücek", "goynucek" },
                    { 1364, 14, "Göynük", "goynuk" },
                    { 1365, 6, "Güdül", "gudul" },
                    { 1366, 33, "Gülnar", "gulnar" },
                    { 1367, 50, "Gülşehir", "gulsehir" },
                    { 1368, 5, "Gümüşhacıköy", "gumushacikoy" },
                    { 1369, 29, "Merkez", "merkez" },
                    { 1370, 7, "Gündoğmuş", "gundogmus" },
                    { 1371, 20, "Güney", "guney" },
                    { 1372, 65, "Gürpınar", "gurpinar" },
                    { 1373, 58, "Gürün", "gurun" },
                    { 1374, 50, "Hacıbektaş", "hacibektas" },
                    { 1375, 42, "Hadim", "hadim" },
                    { 1376, 58, "Hafik", "hafik" },
                    { 1377, 30, "Merkez", "merkez" },
                    { 1378, 63, "Halfeti", "halfeti" },
                    { 1379, 4, "Hamur", "hamur" },
                    { 1380, 75, "Hanak", "hanak" },
                    { 1381, 21, "Hani", "hani" },
                    { 1382, 31, "Hassa", "hassa" },
                    { 1384, 10, "Havran", "havran" },
                    { 1385, 22, "Havsa", "havsa" },
                    { 1386, 55, "Havza", "havza" },
                    { 1387, 6, "Haymana", "haymana" },
                    { 1388, 59, "Hayrabolu", "hayrabolu" },
                    { 1389, 21, "Hazro", "hazro" },
                    { 1390, 44, "Hekimhan", "hekimhan" },
                    { 1391, 54, "Hendek", "hendek" },
                    { 1392, 25, "Hınıs", "hinis" },
                    { 1393, 63, "Hilvan", "hilvan" },
                    { 1394, 13, "Hizan", "hizan" },
                    { 1395, 8, "Hopa", "hopa" },
                    { 1396, 25, "Horasan", "horasan" },
                    { 1397, 62, "Hozat", "hozat" },
                    { 1398, 76, "Merkez", "merkez" },
                    { 1399, 18, "Ilgaz", "ilgaz" },
                    { 1400, 42, "Ilgın", "ilgin" },
                    { 1401, 32, "Merkez", "merkez" },
                    { 1403, 73, "İdil", "idil" },
                    { 1404, 3, "İhsaniye", "ihsaniye" },
                    { 1405, 53, "İkizdere", "ikizdere" },
                    { 1406, 24, "İliç", "ilic" },
                    { 1407, 58, "İmranlı", "imranli" },
                    { 1408, 17, "Gökçeada", "gokceada" },
                    { 1409, 38, "İncesu", "incesu" },
                    { 1410, 37, "İnebolu", "inebolu" },
                    { 1411, 16, "İnegöl", "inegol" },
                    { 1412, 22, "İpsala", "ipsala" },
                    { 1413, 31, "İskenderun", "iskenderun" },
                    { 1414, 19, "İskilip", "iskilip" },
                    { 1415, 27, "İslahiye", "islahiye" },
                    { 1416, 25, "İspir", "ispir" },
                    { 1418, 10, "İvrindi", "ivrindi" },
                    { 1420, 16, "İznik", "iznik" },
                    { 1421, 34, "Kadıköy", "kadikoy" },
                    { 1422, 42, "Kadınhanı", "kadinhani" },
                    { 1423, 80, "Kadirli", "kadirli" },
                    { 1424, 36, "Kağızman", "kagizman" },
                    { 1425, 2, "Kahta", "kahta" },
                    { 1426, 20, "Kale", "kale" },
                    { 1427, 6, "Kalecik", "kalecik" },
                    { 1428, 53, "Kalkandere", "kalkandere" },
                    { 1429, 40, "Kaman", "kaman" },
                    { 1430, 41, "Kandıra", "kandira" },
                    { 1431, 58, "Kangal", "kangal" },
                    { 1432, 35, "Karaburun", "karaburun" },
                    { 1433, 78, "Merkez", "merkez" },
                    { 1434, 16, "Karacabey", "karacabey" },
                    { 1435, 9, "Karacasu", "karacasu" },
                    { 1436, 64, "Karahallı", "karahalli" },
                    { 1437, 1, "Karaisalı", "karaisali" },
                    { 1438, 23, "Karakoçan", "karakocan" },
                    { 1439, 70, "Merkez", "merkez" },
                    { 1440, 41, "Karamürsel", "karamursel" },
                    { 1441, 42, "Karapınar", "karapinar" },
                    { 1442, 54, "Karasu", "karasu" },
                    { 1443, 1, "Karataş", "karatas" },
                    { 1444, 25, "Karayazı", "karayazi" },
                    { 1445, 19, "Kargı", "kargi" },
                    { 1446, 12, "Karlıova", "karliova" },
                    { 1447, 36, "Merkez", "merkez" },
                    { 1448, 35, "Karşıyaka", "karsiyaka" },
                    { 1449, 34, "Kartal", "kartal" },
                    { 1450, 37, "Merkez", "merkez" },
                    { 1451, 7, "Kaş", "kas" },
                    { 1452, 55, "Kavak", "kavak" },
                    { 1453, 54, "Kaynarca", "kaynarca" },
                    { 1455, 23, "Keban", "keban" },
                    { 1456, 32, "Keçiborlu", "keciborlu" },
                    { 1457, 16, "Keles", "keles" },
                    { 1458, 29, "Kelkit", "kelkit" },
                    { 1459, 24, "Kemah", "kemah" },
                    { 1460, 24, "Kemaliye", "kemaliye" },
                    { 1461, 35, "Kemalpaşa", "kemalpasa" },
                    { 1462, 10, "Kepsut", "kepsut" },
                    { 1463, 71, "Keskin", "keskin" },
                    { 1464, 22, "Keşan", "kesan" },
                    { 1465, 28, "Keşap", "kesap" },
                    { 1466, 14, "Kıbrıscık", "kibriscik" },
                    { 1467, 35, "Kınık", "kinik" },
                    { 1468, 31, "Kırıkhan", "kirikhan" },
                    { 1469, 71, "Merkez", "merkez" },
                    { 1470, 45, "Kırkağaç", "kirkagac" },
                    { 1471, 39, "Merkez", "merkez" },
                    { 1472, 40, "Merkez", "merkez" },
                    { 1473, 6, "Kızılcahamam", "kizilcahamam" },
                    { 1474, 47, "Kızıltepe", "kiziltepe" },
                    { 1475, 12, "Kiğı", "kigi" },
                    { 1476, 79, "Merkez", "merkez" },
                    { 1477, 35, "Kiraz", "kiraz" },
                    { 1479, 9, "Koçarlı", "kocarli" },
                    { 1480, 39, "Kofçaz", "kofcaz" },
                    { 1482, 52, "Korgan", "korgan" },
                    { 1483, 7, "Korkuteli", "korkuteli" },
                    { 1484, 58, "Koyulhisar", "koyulhisar" },
                    { 1485, 50, "Kozaklı", "kozakli" },
                    { 1486, 1, "Kozan", "kozan" },
                    { 1487, 72, "Kozluk", "kozluk" },
                    { 1488, 48, "Köyceğiz", "koycegiz" },
                    { 1489, 45, "Kula", "kula" },
                    { 1490, 21, "Kulp", "kulp" },
                    { 1491, 42, "Kulu", "kulu" },
                    { 1492, 7, "Kumluca", "kumluca" },
                    { 1493, 52, "Kumru", "kumru" },
                    { 1494, 18, "Kurşunlu", "kursunlu" },
                    { 1495, 56, "Kurtalan", "kurtalan" },
                    { 1496, 74, "Kurucaşile", "kurucasile" },
                    { 1497, 9, "Kuşadası", "kusadasi" },
                    { 1498, 9, "Kuyucak", "kuyucak" },
                    { 1499, 37, "Küre", "kure" },
                    { 1500, 43, "Merkez", "merkez" },
                    { 1501, 55, "Ladik", "ladik" },
                    { 1502, 22, "Lalapaşa", "lalapasa" },
                    { 1503, 17, "Lapseki", "lapseki" },
                    { 1504, 21, "Lice", "lice" },
                    { 1505, 39, "Lüleburgaz", "luleburgaz" },
                    { 1506, 23, "Maden", "maden" },
                    { 1507, 61, "Maçka", "macka" },
                    { 1508, 26, "Mahmudiye", "mahmudiye" },
                    { 1510, 49, "Malazgirt", "malazgirt" },
                    { 1511, 59, "Malkara", "malkara" },
                    { 1512, 7, "Manavgat", "manavgat" },
                    { 1514, 10, "Manyas", "manyas" },
                    { 1517, 48, "Marmaris", "marmaris" },
                    { 1518, 62, "Mazgirt", "mazgirt" },
                    { 1519, 47, "Mazıdağı", "mazidagi" },
                    { 1520, 19, "Mecitözü", "mecitozu" },
                    { 1521, 35, "Menemen", "menemen" },
                    { 1522, 14, "Mengen", "mengen" },
                    { 1523, 22, "Meriç", "meric" },
                    { 1524, 5, "Merzifon", "merzifon" },
                    { 1525, 52, "Mesudiye", "mesudiye" },
                    { 1526, 47, "Midyat", "midyat" },
                    { 1527, 26, "Mihalıççık", "mihaliccik" },
                    { 1528, 48, "Milas", "milas" },
                    { 1529, 40, "Mucur", "mucur" },
                    { 1530, 16, "Mudanya", "mudanya" },
                    { 1531, 14, "Mudurnu", "mudurnu" },
                    { 1533, 65, "Muradiye", "muradiye" },
                    { 1534, 49, "Merkez", "merkez" },
                    { 1535, 16, "Mustafakemalpaşa", "mustafakemalpasa" },
                    { 1536, 33, "Mut", "mut" },
                    { 1537, 13, "Mutki", "mutki" },
                    { 1538, 59, "Muratlı", "muratli" },
                    { 1539, 6, "Nallıhan", "nallihan" },
                    { 1540, 25, "Narman", "narman" },
                    { 1541, 62, "Nazımiye", "nazimiye" },
                    { 1542, 9, "Nazilli", "nazilli" },
                    { 1543, 50, "Merkez", "merkez" },
                    { 1544, 51, "Merkez", "merkez" },
                    { 1545, 60, "Niksar", "niksar" },
                    { 1546, 27, "Nizip", "nizip" },
                    { 1547, 47, "Nusaybin", "nusaybin" },
                    { 1548, 61, "Of", "of" },
                    { 1549, 27, "Oğuzeli", "oguzeli" },
                    { 1550, 25, "Oltu", "oltu" },
                    { 1551, 25, "Olur", "olur" },
                    { 1553, 16, "Orhaneli", "orhaneli" },
                    { 1554, 16, "Orhangazi", "orhangazi" },
                    { 1555, 18, "Orta", "orta" },
                    { 1556, 19, "Ortaköy", "ortakoy" },
                    { 1557, 68, "Ortaköy", "ortakoy" },
                    { 1558, 19, "Osmancık", "osmancik" },
                    { 1559, 11, "Osmaneli", "osmaneli" },
                    { 1560, 80, "Merkez", "merkez" },
                    { 1561, 78, "Ovacık", "ovacik" },
                    { 1562, 62, "Ovacık", "ovacik" },
                    { 1563, 35, "Ödemiş", "odemis" },
                    { 1564, 47, "Ömerli", "omerli" },
                    { 1565, 65, "Özalp", "ozalp" },
                    { 1566, 23, "Palu", "palu" },
                    { 1567, 25, "Pasinler", "pasinler" },
                    { 1568, 4, "Patnos", "patnos" },
                    { 1569, 53, "Pazar", "pazar" },
                    { 1570, 46, "Pazarcık", "pazarcik" },
                    { 1571, 11, "Pazaryeri", "pazaryeri" },
                    { 1572, 39, "Pehlivanköy", "pehlivankoy" },
                    { 1573, 52, "Perşembe", "persembe" },
                    { 1574, 62, "Pertek", "pertek" },
                    { 1575, 56, "Pervari", "pervari" },
                    { 1576, 38, "Pınarbaşı", "pinarbasi" },
                    { 1577, 39, "Pınarhisar", "pinarhisar" },
                    { 1578, 6, "Polatlı", "polatli" },
                    { 1579, 75, "Posof", "posof" },
                    { 1580, 1, "Pozantı", "pozanti" },
                    { 1581, 62, "Pülümür", "pulumur" },
                    { 1582, 44, "Pütürge", "puturge" },
                    { 1583, 24, "Refahiye", "refahiye" },
                    { 1584, 60, "Reşadiye", "resadiye" },
                    { 1585, 31, "Reyhanlı", "reyhanli" },
                    { 1586, 53, "Merkez", "merkez" },
                    { 1587, 78, "Safranbolu", "safranbolu" },
                    { 1588, 1, "Saimbeyli", "saimbeyli" },
                    { 1590, 45, "Salihli", "salihli" },
                    { 1591, 31, "Samandağ", "samandag" },
                    { 1592, 2, "Samsat", "samsat" },
                    { 1594, 3, "Sandıklı", "sandikli" },
                    { 1595, 54, "Sapanca", "sapanca" },
                    { 1596, 59, "Saray", "saray" },
                    { 1597, 20, "Sarayköy", "saraykoy" },
                    { 1598, 42, "Sarayönü", "sarayonu" },
                    { 1599, 26, "Sarıcakaya", "saricakaya" },
                    { 1600, 45, "Sarıgöl", "sarigol" },
                    { 1601, 36, "Sarıkamış", "sarikamis" },
                    { 1602, 66, "Sarıkaya", "sarikaya" },
                    { 1603, 38, "Sarıoğlan", "sarioglan" },
                    { 1604, 34, "Sarıyer", "sariyer" },
                    { 1605, 38, "Sarız", "sariz" },
                    { 1606, 45, "Saruhanlı", "saruhanli" },
                    { 1607, 72, "Sason", "sason" },
                    { 1608, 10, "Savaştepe", "savastepe" },
                    { 1609, 47, "Savur", "savur" },
                    { 1610, 14, "Seben", "seben" },
                    { 1611, 35, "Seferihisar", "seferihisar" },
                    { 1612, 35, "Selçuk", "selcuk" },
                    { 1613, 45, "Selendi", "selendi" },
                    { 1614, 36, "Selim", "selim" },
                    { 1615, 32, "Senirkent", "senirkent" },
                    { 1616, 7, "Serik", "serik" },
                    { 1617, 42, "Seydişehir", "seydisehir" },
                    { 1618, 26, "Seyitgazi", "seyitgazi" },
                    { 1619, 10, "Sındırgı", "sindirgi" },
                    { 1620, 56, "Merkez", "merkez" },
                    { 1621, 33, "Silifke", "silifke" },
                    { 1622, 34, "Silivri", "silivri" },
                    { 1623, 73, "Silopi", "silopi" },
                    { 1624, 21, "Silvan", "silvan" },
                    { 1625, 43, "Simav", "simav" },
                    { 1626, 3, "Sinanpaşa", "sinanpasa" },
                    { 1627, 57, "Merkez", "merkez" },
                    { 1628, 58, "Merkez", "merkez" },
                    { 1629, 64, "Sivaslı", "sivasli" },
                    { 1630, 63, "Siverek", "siverek" },
                    { 1631, 23, "Sivrice", "sivrice" },
                    { 1632, 26, "Sivrihisar", "sivrihisar" },
                    { 1633, 12, "Solhan", "solhan" },
                    { 1634, 45, "Soma", "soma" },
                    { 1635, 66, "Sorgun", "sorgun" },
                    { 1636, 11, "Söğüt", "sogut" },
                    { 1637, 9, "Söke", "soke" },
                    { 1638, 71, "Sulakyurt", "sulakyurt" },
                    { 1639, 3, "Sultandağı", "sultandagi" },
                    { 1640, 9, "Sultanhisar", "sultanhisar" },
                    { 1641, 5, "Suluova", "suluova" },
                    { 1642, 19, "Sungurlu", "sungurlu" },
                    { 1643, 63, "Suruç", "suruc" },
                    { 1644, 10, "Susurluk", "susurluk" },
                    { 1645, 36, "Susuz", "susuz" },
                    { 1646, 58, "Suşehri", "susehri" },
                    { 1647, 61, "Sürmene", "surmene" },
                    { 1648, 32, "Sütçüler", "sutculer" },
                    { 1649, 18, "Şabanözü", "sabanozu" },
                    { 1650, 58, "Şarkışla", "sarkisla" },
                    { 1651, 32, "Şarkikaraağaç", "sarkikaraagac" },
                    { 1652, 59, "Şarköy", "sarkoy" },
                    { 1653, 8, "Şavşat", "savsat" },
                    { 1654, 28, "Şebinkarahisar", "sebinkarahisar" },
                    { 1655, 66, "Şefaatli", "sefaatli" },
                    { 1656, 30, "Şemdinli", "semdinli" },
                    { 1657, 25, "Şenkaya", "senkaya" },
                    { 1658, 6, "Şereflikoçhisar", "sereflikochisar" },
                    { 1659, 34, "Şile", "sile" },
                    { 1660, 29, "Şiran", "siran" },
                    { 1661, 73, "Merkez", "merkez" },
                    { 1662, 56, "Şirvan", "sirvan" },
                    { 1663, 34, "Şişli", "sisli" },
                    { 1664, 3, "Şuhut", "suhut" },
                    { 1665, 33, "Tarsus", "tarsus" },
                    { 1666, 37, "Taşköprü", "taskopru" },
                    { 1667, 4, "Taşlıçay", "taslicay" },
                    { 1668, 5, "Taşova", "tasova" },
                    { 1669, 13, "Tatvan", "tatvan" },
                    { 1670, 20, "Tavas", "tavas" },
                    { 1671, 43, "Tavşanlı", "tavsanli" },
                    { 1672, 15, "Tefenni", "tefenni" },
                    { 1674, 25, "Tekman", "tekman" },
                    { 1675, 24, "Tercan", "tercan" },
                    { 1676, 55, "Terme", "terme" },
                    { 1677, 35, "Tire", "tire" },
                    { 1678, 28, "Tirebolu", "tirebolu" },
                    { 1679, 60, "Merkez", "merkez" },
                    { 1680, 38, "Tomarza", "tomarza" },
                    { 1681, 61, "Tonya", "tonya" },
                    { 1682, 35, "Torbalı", "torbali" },
                    { 1683, 25, "Tortum", "tortum" },
                    { 1684, 29, "Torul", "torul" },
                    { 1685, 37, "Tosya", "tosya" },
                    { 1687, 1, "Tufanbeyli", "tufanbeyli" },
                    { 1688, 62, "Merkez", "merkez" },
                    { 1689, 45, "Turgutlu", "turgutlu" },
                    { 1690, 60, "Turhal", "turhal" },
                    { 1691, 4, "Tutak", "tutak" },
                    { 1692, 76, "Tuzluca", "tuzluca" },
                    { 1693, 57, "Türkeli", "turkeli" },
                    { 1694, 46, "Türkoğlu", "turkoglu" },
                    { 1695, 48, "Ula", "ula" },
                    { 1696, 52, "Ulubey", "ulubey" },
                    { 1697, 64, "Ulubey", "ulubey" },
                    { 1698, 73, "Uludere", "uludere" },
                    { 1699, 32, "Uluborlu", "uluborlu" },
                    { 1700, 51, "Ulukışla", "ulukisla" },
                    { 1701, 74, "Ulus", "ulus" },
                    { 1703, 35, "Urla", "urla" },
                    { 1704, 64, "Merkez", "merkez" },
                    { 1705, 22, "Uzunköprü", "uzunkopru" },
                    { 1706, 52, "Ünye", "unye" },
                    { 1707, 50, "Ürgüp", "urgup" },
                    { 1708, 34, "Üsküdar", "uskudar" },
                    { 1709, 61, "Vakfıkebir", "vakfikebir" },
                    { 1711, 49, "Varto", "varto" },
                    { 1712, 55, "Vezirköprü", "vezirkopru" },
                    { 1713, 63, "Viranşehir", "viransehir" },
                    { 1714, 39, "Vize", "vize" },
                    { 1715, 38, "Yahyalı", "yahyali" },
                    { 1716, 77, "Merkez", "merkez" },
                    { 1717, 32, "Yalvaç", "yalvac" },
                    { 1718, 18, "Yapraklı", "yaprakli" },
                    { 1719, 48, "Yatağan", "yatagan" },
                    { 1720, 27, "Yavuzeli", "yavuzeli" },
                    { 1721, 31, "Yayladağı", "yayladagi" },
                    { 1722, 17, "Yenice", "yenice" },
                    { 1723, 6, "Yenimahalle", "yenimahalle" },
                    { 1724, 9, "Yenipazar", "yenipazar" },
                    { 1725, 16, "Yenişehir", "yenisehir" },
                    { 1726, 66, "Yerköy", "yerkoy" },
                    { 1727, 38, "Yeşilhisar", "yesilhisar" },
                    { 1728, 15, "Yeşilova", "yesilova" },
                    { 1729, 44, "Yeşilyurt", "yesilyurt" },
                    { 1730, 81, "Yığılca", "yigilca" },
                    { 1731, 58, "Yıldızeli", "yildizeli" },
                    { 1732, 61, "Yomra", "yomra" },
                    { 1733, 66, "Merkez", "merkez" },
                    { 1734, 1, "Yumurtalık", "yumurtalik" },
                    { 1735, 42, "Yunak", "yunak" },
                    { 1736, 8, "Yusufeli", "yusufeli" },
                    { 1737, 30, "Yüksekova", "yuksekova" },
                    { 1738, 58, "Zara", "zara" },
                    { 1739, 34, "Zeytinburnu", "zeytinburnu" },
                    { 1740, 60, "Zile", "zile" },
                    { 1741, 67, "Merkez", "merkez" },
                    { 1742, 48, "Dalaman", "dalaman" },
                    { 1743, 80, "Düziçi", "duzici" },
                    { 1744, 6, "Gölbaşı", "golbasi" },
                    { 1745, 6, "Keçiören", "kecioren" },
                    { 1746, 6, "Mamak", "mamak" },
                    { 1747, 6, "Sincan", "sincan" },
                    { 1748, 1, "Yüreğir", "yuregir" },
                    { 1749, 50, "Acıgöl", "acigol" },
                    { 1750, 12, "Adaklı", "adakli" },
                    { 1751, 45, "Ahmetli", "ahmetli" },
                    { 1752, 38, "Akkışla", "akkisla" },
                    { 1753, 42, "Akören", "akoren" },
                    { 1754, 40, "Akpınar", "akpinar" },
                    { 1755, 32, "Aksu", "aksu" },
                    { 1756, 36, "Akyaka", "akyaka" },
                    { 1757, 1, "Aladağ", "aladag" },
                    { 1758, 67, "Alaplı", "alapli" },
                    { 1759, 26, "Alpu", "alpu" },
                    { 1760, 42, "Altınekin", "altinekin" },
                    { 1761, 74, "Amasra", "amasra" },
                    { 1762, 23, "Arıcak", "aricak" },
                    { 1763, 55, "Asarcık", "asarcik" },
                    { 1764, 43, "Aslanapa", "aslanapa" },
                    { 1765, 18, "Atkaracalar", "atkaracalar" },
                    { 1766, 33, "Aydıncık", "aydincik" },
                    { 1767, 69, "Aydıntepe", "aydintepe" },
                    { 1768, 70, "Ayrancı", "ayranci" },
                    { 1769, 20, "Babadağ", "babadag" },
                    { 1770, 65, "Bahçesaray", "bahcesaray" },
                    { 1771, 3, "Başmakçı", "basmakci" },
                    { 1772, 44, "Battalgazi", "battalgazi" },
                    { 1773, 3, "Bayat", "bayat" },
                    { 1774, 20, "Bekilli", "bekilli" },
                    { 1775, 61, "Beşikdüzü", "besikduzu" },
                    { 1776, 35, "Beydağ", "beydag" },
                    { 1777, 26, "Beylikova", "beylikova" },
                    { 1778, 19, "Boğazkale", "bogazkale" },
                    { 1779, 33, "Bozyazı", "bozyazi" },
                    { 1780, 35, "Buca", "buca" },
                    { 1781, 9, "Buharkent", "buharkent" },
                    { 1782, 34, "Büyükçekmece", "buyukcekmece" },
                    { 1783, 16, "Büyükorhan", "buyukorhan" },
                    { 1784, 81, "Cumayeri", "cumayeri" },
                    { 1785, 46, "Çağlayancerit", "caglayancerit" },
                    { 1786, 65, "Çaldıran", "caldiran" },
                    { 1787, 47, "Dargeçit", "dargecit" },
                    { 1788, 69, "Demirözü", "demirozu" },
                    { 1789, 42, "Derebucak", "derebucak" },
                    { 1790, 43, "Dumlupınar", "dumlupinar" },
                    { 1791, 21, "Eğil", "egil" },
                    { 1792, 31, "Erzin", "erzin" },
                    { 1793, 45, "Gölmarmara", "golmarmara" },
                    { 1794, 81, "Gölyaka", "golyaka" },
                    { 1795, 52, "Gülyalı", "gulyali" },
                    { 1796, 53, "Güneysu", "guneysu" },
                    { 1797, 52, "Gürgentepe", "gurgentepe" },
                    { 1798, 13, "Güroymak", "guroymak" },
                    { 1799, 16, "Harmancık", "harmancik" },
                    { 1800, 63, "Harran", "harran" },
                    { 1801, 49, "Hasköy", "haskoy" },
                    { 1802, 43, "Hisarcık", "hisarcik" },
                    { 1803, 20, "Honaz", "honaz" },
                    { 1804, 42, "Hüyük", "huyuk" },
                    { 1805, 37, "İhsangazi", "ihsangazi" },
                    { 1806, 1, "İmamoğlu", "imamoglu" },
                    { 1807, 9, "İncirliova", "incirliova" },
                    { 1808, 26, "İnönü", "inonu" },
                    { 1809, 3, "İscehisar", "iscehisar" },
                    { 1810, 34, "Kağıthane", "kagithane" },
                    { 1811, 7, "Demre", "demre" },
                    { 1812, 25, "Karaçoban", "karacoban" },
                    { 1813, 15, "Karamanlı", "karamanli" },
                    { 1814, 42, "Karatay", "karatay" },
                    { 1815, 6, "Kahramankazan", "kahramankazan" },
                    { 1816, 15, "Kemer", "kemer" },
                    { 1817, 18, "Kızılırmak", "kizilirmak" },
                    { 1818, 54, "Kocaali", "kocaali" },
                    { 1819, 35, "Konak", "konak" },
                    { 1820, 23, "Kovancılar", "kovancilar" },
                    { 1821, 41, "Körfez", "korfez" },
                    { 1822, 29, "Köse", "kose" },
                    { 1823, 34, "Küçükçekmece", "kucukcekmece" },
                    { 1824, 10, "Marmara", "marmara" },
                    { 1825, 59, "Marmaraereğlisi", "marmaraereglisi" },
                    { 1826, 35, "Menderes", "menderes" },
                    { 1827, 42, "Meram", "meram" },
                    { 1828, 8, "Murgul", "murgul" },
                    { 1829, 16, "Nilüfer", "nilufer" },
                    { 1830, 55, "19 Mayıs", "19-mayis" },
                    { 1831, 48, "Ortaca", "ortaca" },
                    { 1832, 16, "Osmangazi", "osmangazi" },
                    { 1833, 54, "Pamukova", "pamukova" },
                    { 1834, 60, "Pazar", "pazar" },
                    { 1835, 34, "Pendik", "pendik" },
                    { 1836, 37, "Pınarbaşı", "pinarbasi" },
                    { 1837, 28, "Piraziz", "piraziz" },
                    { 1838, 55, "Salıpazarı", "salipazari" },
                    { 1839, 42, "Selçuklu", "selcuklu" },
                    { 1840, 20, "Serinhisar", "serinhisar" },
                    { 1841, 27, "Şahinbey", "sahinbey" },
                    { 1842, 61, "Şalpazarı", "salpazari" },
                    { 1843, 43, "Şaphane", "saphane" },
                    { 1844, 27, "Şehitkamil", "sehitkamil" },
                    { 1845, 37, "Şenpazar", "senpazar" },
                    { 1846, 38, "Talas", "talas" },
                    { 1847, 54, "Taraklı", "tarakli" },
                    { 1848, 42, "Taşkent", "taskent" },
                    { 1849, 55, "Tekkeköy", "tekkekoy" },
                    { 1850, 19, "Uğurludağ", "ugurludag" },
                    { 1851, 25, "Uzundere", "uzundere" },
                    { 1852, 34, "Ümraniye", "umraniye" },
                    { 1853, 24, "Üzümlü", "uzumlu" },
                    { 1854, 28, "Yağlıdere", "yaglidere" },
                    { 1855, 12, "Yayladere", "yayladere" },
                    { 1856, 78, "Yenice", "yenice" },
                    { 1857, 11, "Yenipazar", "yenipazar" },
                    { 1858, 60, "Yeşilyurt", "yesilyurt" },
                    { 1859, 16, "Yıldırım", "yildirim" },
                    { 1860, 68, "Ağaçören", "agacoren" },
                    { 1861, 68, "Güzelyurt", "guzelyurt" },
                    { 1862, 70, "Kazımkarabekir", "kazimkarabekir" },
                    { 1863, 38, "Kocasinan", "kocasinan" },
                    { 1864, 38, "Melikgazi", "melikgazi" },
                    { 1865, 25, "Pazaryolu", "pazaryolu" },
                    { 1866, 68, "Sarıyahşi", "sariyahsi" },
                    { 1867, 37, "Ağlı", "agli" },
                    { 1868, 42, "Ahırlı", "ahirli" },
                    { 1869, 40, "Akçakent", "akcakent" },
                    { 1870, 58, "Akıncılar", "akincilar" },
                    { 1871, 20, "Pamukkale", "pamukkale" },
                    { 1872, 6, "Akyurt", "akyurt" },
                    { 1873, 23, "Alacakaya", "alacakaya" },
                    { 1874, 15, "Altınyayla", "altinyayla" },
                    { 1875, 58, "Altınyayla", "altinyayla" },
                    { 1876, 51, "Altunhisar", "altunhisar" },
                    { 1877, 66, "Aydıncık", "aydincik" },
                    { 1878, 56, "Tillo", "tillo" },
                    { 1879, 55, "Ayvacık", "ayvacik" },
                    { 1880, 71, "Bahşılı", "bahsili" },
                    { 1881, 20, "Baklan", "baklan" },
                    { 1882, 71, "Balışeyh", "baliseyh" },
                    { 1883, 60, "Başçiftlik", "basciftlik" },
                    { 1884, 70, "Başyayla", "basyayla" },
                    { 1885, 18, "Bayramören", "bayramoren" },
                    { 1886, 34, "Bayrampaşa", "bayrampasa" },
                    { 1887, 31, "Belen", "belen" },
                    { 1888, 20, "Beyağaç", "beyagac" },
                    { 1889, 20, "Bozkurt", "bozkurt" },
                    { 1890, 40, "Boztepe", "boztepe" },
                    { 1891, 52, "Çamaş", "camas" },
                    { 1892, 33, "Çamlıyayla", "camliyayla" },
                    { 1893, 28, "Çamoluk", "camoluk" },
                    { 1894, 28, "Çanakçı", "canakci" },
                    { 1895, 66, "Çandır", "candir" },
                    { 1896, 61, "Çarşıbaşı", "carsibasi" },
                    { 1897, 52, "Çatalpınar", "catalpinar" },
                    { 1898, 43, "Çavdarhisar", "cavdarhisar" },
                    { 1899, 15, "Çavdır", "cavdir" },
                    { 1900, 52, "Çaybaşı", "caybasi" },
                    { 1901, 71, "Çelebi", "celebi" },
                    { 1902, 42, "Çeltik", "celtik" },
                    { 1903, 15, "Çeltikçi", "celtikci" },
                    { 1904, 51, "Çiftlik", "ciftlik" },
                    { 1905, 81, "Çilimli", "cilimli" },
                    { 1906, 3, "Çobanlar", "cobanlar" },
                    { 1907, 42, "Derbent", "derbent" },
                    { 1908, 53, "Derepazarı", "derepazari" },
                    { 1909, 61, "Dernekpazarı", "dernekpazari" },
                    { 1910, 57, "Dikmen", "dikmen" },
                    { 1911, 19, "Dodurga", "dodurga" },
                    { 1912, 28, "Doğankent", "dogankent" },
                    { 1913, 58, "Doğanşar", "dogansar" },
                    { 1914, 44, "Doğanyol", "doganyol" },
                    { 1915, 37, "Doğanyurt", "doganyurt" },
                    { 1916, 14, "Dörtdivan", "dortdivan" },
                    { 1917, 61, "Düzköy", "duzkoy" },
                    { 1918, 65, "Edremit", "edremit" },
                    { 1919, 46, "Ekinözü", "ekinozu" },
                    { 1920, 42, "Emirgazi", "emirgazi" },
                    { 1921, 68, "Eskil", "eskil" },
                    { 1922, 6, "Etimesgut", "etimesgut" },
                    { 1923, 3, "Evciler", "evciler" },
                    { 1924, 6, "Evren", "evren" },
                    { 1925, 54, "Ferizli", "ferizli" },
                    { 1926, 67, "Gökçebey", "gokcebey" },
                    { 1927, 58, "Gölova", "golova" },
                    { 1928, 10, "Gömeç", "gomec" },
                    { 1929, 32, "Gönen", "gonen" },
                    { 1930, 28, "Güce", "guce" },
                    { 1931, 73, "Güçlükonak", "guclukonak" },
                    { 1932, 68, "Gülağaç", "gulagac" },
                    { 1933, 42, "Güneysınır", "guneysinir" },
                    { 1934, 26, "Günyüzü", "gunyuzu" },
                    { 1935, 16, "Gürsu", "gursu" },
                    { 1936, 38, "Hacılar", "hacilar" },
                    { 1937, 42, "Halkapınar", "halkapinar" },
                    { 1938, 5, "Hamamözü", "hamamozu" },
                    { 1939, 26, "Han", "han" },
                    { 1940, 37, "Hanönü", "hanonu" },
                    { 1941, 72, "Hasankeyf", "hasankeyf" },
                    { 1942, 61, "Hayrat", "hayrat" },
                    { 1943, 53, "Hemşin", "hemsin" },
                    { 1944, 3, "Hocalar", "hocalar" },
                    { 1945, 25, "Aziziye", "aziziye" },
                    { 1946, 7, "İbradı", "ibradi" },
                    { 1947, 52, "İkizce", "ikizce" },
                    { 1948, 11, "İnhisar", "inhisar" },
                    { 1949, 53, "İyidere", "iyidere" },
                    { 1950, 52, "Kabadüz", "kabaduz" },
                    { 1951, 52, "Kabataş", "kabatas" },
                    { 1952, 66, "Kadışehri", "kadisehri" },
                    { 1953, 44, "Kale", "kale" },
                    { 1954, 71, "Karakeçili", "karakecili" },
                    { 1955, 54, "Karapürçek", "karapurcek" },
                    { 1956, 27, "Karkamış", "karkamis" },
                    { 1957, 9, "Karpuzlu", "karpuzlu" },
                    { 1958, 48, "Kavaklıdere", "kavaklidere" },
                    { 1959, 7, "Kemer", "kemer" },
                    { 1960, 16, "Kestel", "kestel" },
                    { 1961, 3, "Kızılören", "kiziloren" },
                    { 1962, 21, "Kocaköy", "kocakoy" },
                    { 1963, 18, "Korgun", "korgun" },
                    { 1964, 49, "Korkut", "korkut" },
                    { 1965, 45, "Köprübaşı", "koprubasi" },
                    { 1966, 61, "Köprübaşı", "koprubasi" },
                    { 1967, 25, "Köprüköy", "koprukoy" },
                    { 1968, 9, "Köşk", "kosk" },
                    { 1969, 44, "Kuluncak", "kuluncak" },
                    { 1970, 31, "Kumlu", "kumlu" },
                    { 1971, 29, "Kürtün", "kurtun" },
                    { 1972, 19, "Laçin", "lacin" },
                    { 1973, 26, "Mihalgazi", "mihalgazi" },
                    { 1974, 27, "Nurdağı", "nurdagi" },
                    { 1975, 46, "Nurhak", "nurhak" },
                    { 1976, 19, "Oğuzlar", "oguzlar" },
                    { 1977, 24, "Otlukbeli", "otlukbeli" },
                    { 1978, 38, "Özvatan", "ozvatan" },
                    { 1979, 43, "Pazarlar", "pazarlar" },
                    { 1980, 65, "Saray", "saray" },
                    { 1981, 57, "Saraydüzü", "sarayduzu" },
                    { 1982, 66, "Saraykent", "saraykent" },
                    { 1983, 70, "Sarıveliler", "sariveliler" },
                    { 1984, 37, "Seydiler", "seydiler" },
                    { 1985, 2, "Sincik", "sincik" },
                    { 1986, 54, "Söğütlü", "sogutlu" },
                    { 1987, 60, "Sulusaray", "sulusaray" },
                    { 1988, 22, "Süloğlu", "suloglu" },
                    { 1989, 2, "Tut", "tut" },
                    { 1990, 42, "Tuzlukçu", "tuzlukcu" },
                    { 1991, 58, "Ulaş", "ulas" },
                    { 1992, 71, "Yahşihan", "yahsihan" },
                    { 1993, 55, "Yakakent", "yakakent" },
                    { 1994, 42, "Yalıhüyük", "yalihuyuk" },
                    { 1995, 44, "Yazıhan", "yazihan" },
                    { 1996, 12, "Yedisu", "yedisu" },
                    { 1997, 14, "Yeniçağa", "yenicaga" },
                    { 1998, 66, "Yenifakılı", "yenifakili" },
                    { 2000, 9, "Didim", "didim" },
                    { 2001, 32, "Yenişarbademli", "yenisarbademli" },
                    { 2002, 47, "Yeşilli", "yesilli" },
                    { 2003, 34, "Avcılar", "avcilar" },
                    { 2004, 34, "Bağcılar", "bagcilar" },
                    { 2005, 34, "Bahçelievler", "bahcelievler" },
                    { 2006, 35, "Balçova", "balcova" },
                    { 2007, 35, "Çiğli", "cigli" },
                    { 2008, 75, "Damal", "damal" },
                    { 2009, 35, "Gaziemir", "gaziemir" },
                    { 2010, 34, "Güngören", "gungoren" },
                    { 2011, 76, "Karakoyunlu", "karakoyunlu" },
                    { 2012, 34, "Maltepe", "maltepe" },
                    { 2013, 35, "Narlıdere", "narlidere" },
                    { 2014, 34, "Sultanbeyli", "sultanbeyli" },
                    { 2015, 34, "Tuzla", "tuzla" },
                    { 2016, 34, "Esenler", "esenler" },
                    { 2017, 81, "Gümüşova", "gumusova" },
                    { 2018, 35, "Güzelbahçe", "guzelbahce" },
                    { 2019, 77, "Altınova", "altinova" },
                    { 2020, 77, "Armutlu", "armutlu" },
                    { 2021, 77, "Çınarcık", "cinarcik" },
                    { 2022, 77, "Çiftlikköy", "ciftlikkoy" },
                    { 2023, 79, "Elbeyli", "elbeyli" },
                    { 2024, 79, "Musabeyli", "musabeyli" },
                    { 2025, 79, "Polateli", "polateli" },
                    { 2026, 77, "Termal", "termal" },
                    { 2027, 80, "Hasanbeyli", "hasanbeyli" },
                    { 2028, 80, "Sumbas", "sumbas" },
                    { 2029, 80, "Toprakkale", "toprakkale" },
                    { 2030, 41, "Derince", "derince" },
                    { 2031, 81, "Kaynaşlı", "kaynasli" },
                    { 2032, 1, "Sarıçam", "saricam" },
                    { 2033, 1, "Çukurova", "cukurova" },
                    { 2034, 6, "Pursaklar", "pursaklar" },
                    { 2035, 7, "Aksu", "aksu" },
                    { 2036, 7, "Döşemealtı", "dosemealti" },
                    { 2037, 7, "Kepez", "kepez" },
                    { 2038, 7, "Konyaaltı", "konyaalti" },
                    { 2039, 7, "Muratpaşa", "muratpasa" },
                    { 2040, 21, "Bağlar", "baglar" },
                    { 2041, 21, "Kayapınar", "kayapinar" },
                    { 2042, 21, "Sur", "sur" },
                    { 2043, 21, "Yenişehir", "yenisehir" },
                    { 2044, 25, "Palandöken", "palandoken" },
                    { 2045, 25, "Yakutiye", "yakutiye" },
                    { 2046, 26, "Odunpazarı", "odunpazari" },
                    { 2047, 26, "Tepebaşı", "tepebasi" },
                    { 2048, 34, "Arnavutköy", "arnavutkoy" },
                    { 2049, 34, "Ataşehir", "atasehir" },
                    { 2050, 34, "Başakşehir", "basaksehir" },
                    { 2051, 34, "Beylikdüzü", "beylikduzu" },
                    { 2052, 34, "Çekmeköy", "cekmekoy" },
                    { 2053, 34, "Esenyurt", "esenyurt" },
                    { 2054, 34, "Sancaktepe", "sancaktepe" },
                    { 2055, 34, "Sultangazi", "sultangazi" },
                    { 2056, 35, "Bayraklı", "bayrakli" },
                    { 2057, 35, "Karabağlar", "karabaglar" },
                    { 2058, 41, "Başiskele", "basiskele" },
                    { 2059, 41, "Çayırova", "cayirova" },
                    { 2060, 41, "Darıca", "darica" },
                    { 2061, 41, "Dilovası", "dilovasi" },
                    { 2062, 41, "İzmit", "izmit" },
                    { 2063, 41, "Kartepe", "kartepe" },
                    { 2064, 33, "Akdeniz", "akdeniz" },
                    { 2065, 33, "Mezitli", "mezitli" },
                    { 2066, 33, "Toroslar", "toroslar" },
                    { 2067, 33, "Yenişehir", "yenisehir" },
                    { 2068, 54, "Adapazarı", "adapazari" },
                    { 2069, 54, "Arifiye", "arifiye" },
                    { 2070, 54, "Erenler", "erenler" },
                    { 2071, 54, "Serdivan", "serdivan" },
                    { 2072, 55, "Atakum", "atakum" },
                    { 2073, 55, "Canik", "canik" },
                    { 2074, 55, "İlkadım", "ilkadim" },
                    { 2076, 9, "Efeler", "efeler" },
                    { 2077, 10, "Altıeylül", "altieylul" },
                    { 2078, 10, "Karesi", "karesi" },
                    { 2079, 20, "Merkezefendi", "merkezefendi" },
                    { 2080, 31, "Antakya", "antakya" },
                    { 2081, 31, "Arsuz", "arsuz" },
                    { 2082, 31, "Defne", "defne" },
                    { 2083, 31, "Payas", "payas" },
                    { 2084, 46, "Dulkadiroğlu", "dulkadiroglu" },
                    { 2085, 46, "Onikişubat", "onikisubat" },
                    { 2086, 45, "Şehzadeler", "sehzadeler" },
                    { 2087, 45, "Yunusemre", "yunusemre" },
                    { 2088, 47, "Artuklu", "artuklu" },
                    { 2089, 48, "Menteşe", "mentese" },
                    { 2090, 48, "Seydikemer", "seydikemer" },
                    { 2091, 63, "Eyyübiye", "eyyubiye" },
                    { 2092, 63, "Haliliye", "haliliye" },
                    { 2093, 63, "Karaköprü", "karakopru" },
                    { 2094, 59, "Ergene", "ergene" },
                    { 2095, 59, "Kapaklı", "kapakli" },
                    { 2096, 59, "Süleymanpaşa", "suleymanpasa" },
                    { 2097, 61, "Ortahisar", "ortahisar" },
                    { 2098, 65, "İpekyolu", "ipekyolu" },
                    { 2099, 65, "Tuşba", "tusba" },
                    { 2100, 67, "Kilimli", "kilimli" },
                    { 2101, 67, "Kozlu", "kozlu" },
                    { 2103, 52, "Altınordu", "altinordu" },
                    { 2105, 8, "Kemalpaşa", "kemalpasa" },
                    { 2106, 68, "Sultanhanı", "sultanhani" },
                    { 2107, 30, "Derecik", "derecik" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1101);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1102);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1103);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1104);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1105);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1106);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1107);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1108);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1109);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1110);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1111);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1112);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1113);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1114);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1115);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1116);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1117);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1118);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1119);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1120);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1121);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1122);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1123);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1124);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1125);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1126);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1127);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1128);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1129);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1130);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1131);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1132);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1133);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1134);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1135);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1136);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1139);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1140);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1141);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1142);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1143);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1144);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1145);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1146);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1147);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1148);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1149);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1150);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1151);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1152);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1153);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1154);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1155);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1156);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1157);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1158);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1160);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1161);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1162);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1163);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1164);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1165);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1166);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1167);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1169);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1170);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1171);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1172);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1173);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1174);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1175);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1176);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1177);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1178);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1179);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1180);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1181);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1182);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1183);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1184);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1185);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1186);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1187);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1188);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1189);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1190);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1191);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1192);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1193);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1194);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1195);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1196);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1197);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1198);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1199);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1200);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1201);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1202);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1203);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1204);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1205);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1206);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1207);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1208);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1209);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1210);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1211);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1212);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1213);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1214);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1215);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1216);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1218);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1219);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1220);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1221);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1222);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1223);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1224);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1225);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1226);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1227);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1228);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1229);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1230);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1231);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1232);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1233);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1234);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1235);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1236);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1237);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1238);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1239);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1240);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1241);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1242);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1243);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1244);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1245);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1246);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1247);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1248);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1249);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1250);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1251);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1252);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1253);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1254);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1255);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1256);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1257);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1258);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1259);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1260);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1261);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1262);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1263);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1264);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1265);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1266);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1267);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1268);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1269);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1270);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1272);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1273);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1274);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1275);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1276);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1277);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1278);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1279);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1280);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1281);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1282);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1283);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1285);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1286);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1287);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1288);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1289);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1290);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1291);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1292);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1293);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1294);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1295);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1296);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1297);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1298);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1299);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1300);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1301);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1302);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1303);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1304);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1306);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1307);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1308);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1309);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1310);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1311);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1312);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1313);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1314);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1315);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1316);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1317);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1318);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1320);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1321);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1323);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1324);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1325);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1326);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1327);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1328);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1329);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1330);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1331);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1332);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1333);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1334);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1336);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1337);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1338);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1339);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1340);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1341);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1342);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1343);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1344);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1345);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1346);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1347);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1348);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1349);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1350);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1351);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1352);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1353);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1354);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1355);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1356);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1357);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1358);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1359);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1360);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1361);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1362);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1363);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1364);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1365);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1366);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1367);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1368);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1369);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1370);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1371);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1372);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1373);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1374);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1375);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1376);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1377);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1378);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1379);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1380);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1381);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1382);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1384);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1385);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1386);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1387);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1388);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1389);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1390);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1391);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1392);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1393);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1394);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1395);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1396);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1397);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1398);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1399);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1400);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1401);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1403);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1404);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1405);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1406);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1407);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1408);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1409);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1410);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1411);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1412);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1413);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1414);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1415);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1416);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1418);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1420);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1421);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1422);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1423);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1424);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1425);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1426);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1427);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1428);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1429);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1430);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1431);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1432);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1433);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1434);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1435);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1436);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1437);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1438);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1439);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1440);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1441);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1442);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1443);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1444);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1445);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1446);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1447);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1448);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1449);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1450);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1451);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1452);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1453);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1455);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1456);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1457);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1458);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1459);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1460);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1461);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1462);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1463);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1464);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1465);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1466);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1467);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1468);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1469);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1470);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1471);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1472);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1473);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1474);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1475);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1476);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1477);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1479);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1480);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1482);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1483);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1484);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1485);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1486);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1487);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1488);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1489);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1490);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1491);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1492);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1493);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1494);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1495);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1496);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1497);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1498);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1499);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1500);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1501);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1502);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1503);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1504);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1505);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1506);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1507);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1508);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1510);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1511);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1512);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1514);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1517);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1518);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1519);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1520);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1521);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1522);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1523);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1524);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1525);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1526);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1527);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1528);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1529);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1530);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1531);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1533);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1534);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1535);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1536);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1537);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1538);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1539);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1540);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1541);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1542);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1543);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1544);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1545);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1546);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1547);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1548);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1549);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1550);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1551);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1553);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1554);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1555);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1556);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1557);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1558);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1559);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1560);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1561);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1562);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1563);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1564);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1565);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1566);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1567);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1568);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1569);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1570);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1571);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1572);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1573);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1574);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1575);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1576);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1577);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1578);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1579);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1580);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1581);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1582);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1583);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1584);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1585);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1586);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1587);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1588);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1590);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1591);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1592);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1594);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1595);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1596);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1597);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1598);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1599);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1600);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1601);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1602);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1603);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1604);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1605);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1606);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1607);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1608);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1609);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1610);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1611);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1612);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1613);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1614);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1615);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1616);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1617);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1618);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1619);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1620);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1621);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1622);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1623);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1624);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1625);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1626);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1627);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1628);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1629);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1630);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1631);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1632);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1633);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1634);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1635);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1636);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1637);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1638);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1639);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1640);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1641);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1642);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1643);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1644);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1645);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1646);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1647);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1648);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1649);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1650);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1651);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1652);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1653);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1654);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1655);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1656);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1657);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1658);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1659);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1660);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1661);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1662);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1663);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1664);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1665);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1666);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1667);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1668);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1669);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1670);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1671);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1672);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1674);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1675);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1676);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1677);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1678);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1679);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1680);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1681);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1682);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1683);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1684);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1685);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1687);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1688);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1689);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1690);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1691);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1692);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1693);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1694);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1695);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1696);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1697);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1698);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1699);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1700);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1701);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1703);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1704);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1705);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1706);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1707);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1708);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1709);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1711);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1712);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1713);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1714);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1715);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1716);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1717);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1718);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1719);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1720);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1721);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1722);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1723);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1724);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1725);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1726);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1727);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1728);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1729);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1730);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1731);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1732);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1733);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1734);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1735);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1736);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1737);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1738);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1739);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1740);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1741);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1742);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1743);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1744);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1745);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1746);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1747);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1748);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1749);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1750);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1751);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1752);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1753);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1754);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1755);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1756);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1757);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1758);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1759);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1760);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1761);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1762);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1763);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1764);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1765);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1766);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1767);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1768);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1769);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1770);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1771);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1772);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1773);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1774);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1775);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1776);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1777);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1778);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1779);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1780);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1781);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1782);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1783);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1784);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1785);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1786);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1787);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1788);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1789);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1790);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1791);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1792);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1793);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1794);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1795);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1796);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1797);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1798);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1799);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1800);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1801);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1802);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1803);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1804);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1805);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1806);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1807);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1808);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1809);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1810);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1811);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1812);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1813);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1814);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1815);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1816);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1817);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1818);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1819);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1820);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1821);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1822);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1823);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1824);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1825);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1826);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1827);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1828);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1829);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1830);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1831);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1832);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1833);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1834);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1835);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1836);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1837);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1838);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1839);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1840);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1841);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1842);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1843);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1844);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1845);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1846);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1847);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1848);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1849);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1850);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1851);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1852);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1853);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1854);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1855);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1856);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1857);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1858);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1859);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1860);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1861);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1862);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1863);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1864);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1865);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1866);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1867);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1868);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1869);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1870);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1871);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1872);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1873);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1874);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1875);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1876);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1877);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1878);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1879);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1880);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1881);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1882);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1883);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1884);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1885);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1886);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1887);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1888);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1889);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1890);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1891);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1892);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1893);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1894);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1895);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1896);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1897);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1898);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1899);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1900);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1901);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1902);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1903);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1904);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1905);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1906);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1907);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1908);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1909);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1910);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1911);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1912);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1913);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1914);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1915);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1916);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1917);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1918);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1919);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1920);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1921);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1922);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1923);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1924);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1925);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1926);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1927);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1928);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1929);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1930);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1931);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1932);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1933);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1934);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1935);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1936);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1937);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1938);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1939);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1940);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1941);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1942);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1943);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1944);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1945);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1946);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1947);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1948);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1949);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1950);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1951);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1952);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1953);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1954);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1955);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1956);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1957);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1958);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1959);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1960);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1961);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1962);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1963);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1964);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1965);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1966);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1967);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1968);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1969);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1970);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1971);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1972);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1973);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1974);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1975);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1976);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1977);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1978);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1979);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1980);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1981);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1982);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1983);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1984);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1985);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1986);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1987);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1988);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1989);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1990);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1991);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1992);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1993);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1994);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1995);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1996);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1997);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 1998);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2000);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2001);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2002);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2003);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2004);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2005);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2006);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2007);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2008);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2009);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2010);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2011);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2012);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2013);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2014);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2015);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2016);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2017);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2018);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2019);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2020);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2021);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2022);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2023);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2024);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2025);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2026);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2027);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2028);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2029);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2030);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2031);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2032);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2033);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2034);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2035);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2036);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2037);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2038);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2039);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2040);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2041);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2042);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2043);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2044);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2045);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2046);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2047);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2048);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2049);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2050);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2051);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2052);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2053);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2054);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2055);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2056);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2057);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2058);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2059);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2060);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2061);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2062);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2063);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2064);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2065);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2066);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2067);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2068);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2069);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2070);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2071);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2072);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2073);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2074);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2076);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2077);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2078);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2079);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2080);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2081);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2082);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2083);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2084);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2085);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2086);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2087);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2088);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2089);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2090);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2091);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2092);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2093);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2094);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2095);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2096);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2097);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2098);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2099);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2100);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2101);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2103);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2105);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2106);

            migrationBuilder.DeleteData(
                table: "districts",
                keyColumn: "id",
                keyValue: 2107);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "cities",
                keyColumn: "id",
                keyValue: 81);
        }
    }
}
