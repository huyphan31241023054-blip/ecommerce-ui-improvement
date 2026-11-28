-- Dữ liệu phim hư cấu tự biên soạn cho bài thực hành của Phan Nhật Huy.
-- Chạy sau dotnet ef database update. Lệnh không thêm trùng tựa phim.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF NOT EXISTS (SELECT 1 FROM Genres WHERE Name=N'Viễn tưởng') INSERT Genres(Name) VALUES (N'Viễn tưởng');
IF NOT EXISTS (SELECT 1 FROM Genres WHERE Name=N'Tâm lý') INSERT Genres(Name) VALUES (N'Tâm lý');
IF NOT EXISTS (SELECT 1 FROM Genres WHERE Name=N'Phiêu lưu') INSERT Genres(Name) VALUES (N'Phiêu lưu');
IF NOT EXISTS (SELECT 1 FROM Movies WHERE Title=N'Chuyến tàu qua sao')
INSERT Movies(Title,Summary,ReleaseDate,Genre,GenreID,Price,Rated,PicturePath)
SELECT N'Chuyến tàu qua sao',N'Một chuyến tàu tưởng tượng nối những hành tinh xa lạ, nơi người dẫn đường học cách tìm lại ngôi nhà của mình. Phim mẫu tự xây dựng cho bài thực hành.',DATEADD(day,30,CAST(GETDATE() AS date)),CAST(ID AS nvarchar(10)),ID,59000,4.5,N'/images/chuyen-tau-qua-sao.jpg'
FROM Genres WHERE Name=N'Viễn tưởng';
IF NOT EXISTS (SELECT 1 FROM Movies WHERE Title=N'Thành phố sau mưa')
INSERT Movies(Title,Summary,ReleaseDate,Genre,GenreID,Price,Rated,PicturePath)
SELECT N'Thành phố sau mưa',N'Trong một thành phố hư cấu, hai người hàng xóm tìm lại sự kết nối qua những bức thư để quên dưới mái hiên. Phim mẫu tự xây dựng cho bài thực hành.',DATEADD(day,45,CAST(GETDATE() AS date)),CAST(ID AS nvarchar(10)),ID,49000,4.0,N'/images/thanh-pho-sau-mua.jpg'
FROM Genres WHERE Name=N'Tâm lý';
IF NOT EXISTS (SELECT 1 FROM Movies WHERE Title=N'Bản đồ mùa hè')
INSERT Movies(Title,Summary,ReleaseDate,Genre,GenreID,Price,Rated,PicturePath)
SELECT N'Bản đồ mùa hè',N'Ba người bạn đi theo tấm bản đồ tự vẽ qua những ngọn đồi và dòng sông, khám phá giá trị của tình bạn. Phim mẫu tự xây dựng cho bài thực hành.',DATEADD(day,60,CAST(GETDATE() AS date)),CAST(ID AS nvarchar(10)),ID,69000,4.2,N'/images/ban-do-mua-he.jpg'
FROM Genres WHERE Name=N'Phiêu lưu';
IF NOT EXISTS (SELECT 1 FROM Movies WHERE Title=N'Tín hiệu cuối chân trời')
INSERT Movies(Title,Summary,ReleaseDate,Genre,GenreID,Price,Rated,PicturePath)
SELECT N'Tín hiệu cuối chân trời',N'Một trạm quan sát hư cấu nhận tín hiệu lạ từ rìa vũ trụ, mở ra hành trình giải mã về sự sống và niềm hy vọng. Phim mẫu tự xây dựng cho bài thực hành.',DATEADD(day,90,CAST(GETDATE() AS date)),CAST(ID AS nvarchar(10)),ID,79000,4.7,N'/images/tin-hieu-cuoi-chan-troi.jpg'
FROM Genres WHERE Name=N'Viễn tưởng';
IF NOT EXISTS (SELECT 1 FROM Movies WHERE Title=N'Lối về miền gió')
INSERT Movies(Title,Summary,ReleaseDate,Genre,GenreID,Price,Rated,PicturePath)
SELECT N'Lối về miền gió',N'Một người lữ hành mang chiếc diều cũ băng qua miền đồi tưởng tượng để tìm con đường trở về. Phim mẫu tự xây dựng cho bài thực hành.',DATEADD(day,120,CAST(GETDATE() AS date)),CAST(ID AS nvarchar(10)),ID,59000,4.1,N'/images/loi-ve-mien-gio.jpg'
FROM Genres WHERE Name=N'Phiêu lưu';
COMMIT;