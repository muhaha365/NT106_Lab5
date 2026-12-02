# Bàn giao session Lab 5 Lập trình mạng căn bản

Cập nhật theo session đến ngày 02/12/2026. Người dùng đang làm Lab 5 môn NT106 về gửi và nhận email trong C#. Đã thiết lập MDaemon, sử dụng Outlook, thực hành SMTP/IMAP qua Telnet, thực hiện Bài 1 và Bài 2. Bài 3 đã được triển khai, sau đó Bài 2 và Bài 3 được rút gọn theo yêu cầu mới của người dùng ngày 02/12/2026. Tài liệu này dùng để tiếp tục ở session mới; không chứa mật khẩu.

## Bắt đầu session mới

1. Đọc tài liệu này, sau đó kiểm tra code hiện có trước khi chỉnh sửa.
2. Hỏi hoặc tiếp nhận yêu cầu tiếp theo của người dùng; chưa có yêu cầu triển khai thêm chức năng ngoài Bài 3.
3. Nếu người dùng cần chạy thử, mở solution, đảm bảo MDaemon chạy, nhấn F5 và chọn Bài 3 trên form `Lab5`.
4. Nếu chuẩn bị báo cáo, cần người dùng kiểm tra gửi/nhận giữa các tài khoản trên giao diện và chụp màn hình. Chưa tạo báo cáo hoặc đóng gói bài nộp trong session này.

Người dùng trao đổi bằng tiếng Việt, muốn hướng dẫn từng bước phù hợp sinh viên khi hỏi “hướng dẫn”; riêng Bài 3 đã yêu cầu assistant làm trực tiếp. Ưu tiên code ngắn, dễ hiểu theo PDF. Không tự thêm tính năng hoặc lớp dịch vụ phức tạp. Bài 1 chỉ sửa khi thực sự cần thiết.

## Workspace và tài liệu gốc

- Workspace: `C:\Users\longlong\Documents\DaiHoc\HK1 2026-2027\LTMCB\Lab\Lab05_25521049`.
- Solution: `Lab05_25521049.slnx`.
- Project: `Lab05_25521049\Lab05_25521049.csproj`.
- Loại project: C# Windows Forms, .NET Framework 4.7.2, cấu trúc csproj kiểu cũ.
- Tài liệu thật: `Lab 5 - Sending _ Receiving Email in C.pdf`, gồm 14 trang.
- `note.ini` chứa ghi chú/câu hỏi của người dùng, không phải đề lab. File có thông tin đăng nhập; không in toàn bộ hoặc sao chép mật khẩu vào tài liệu/code/log.
- Khi kiểm tra, workspace không phải Git repository. Không có commit hay PR được tạo.
- Không tìm thấy `AGENTS.md` trong workspace và các thư mục cha khi bắt đầu làm Bài 3.

Các phần trong PDF:

| Trang | Nội dung |
| --- | --- |
| 4–8 | Cài MDaemon, tạo tài khoản và cấu hình Outlook |
| 9–10 | Gửi mail qua SMTP bằng Telnet |
| 11 | Đọc mail qua IMAP bằng Telnet; bắt đầu Bài 1 |
| 12 | Code mẫu Bài 1 gửi email bằng System.Net.Mail |
| 13 | Bài 2 đọc email bằng MailKit; Bài 3 mở rộng thành email client |
| 14 | Yêu cầu source code và báo cáo có ảnh chụp, mô tả hoạt động |

## Cấu hình MDaemon đã sử dụng

| Thông số | Giá trị |
| --- | --- |
| Thư mục cài | `C:\MDaemon` |
| Domain | `25521049.nt106` |
| FQDN trong cấu hình | `mail.25521049.nt106` |
| Tài khoản chính | `longnguyen@25521049.nt106` |
| Tài khoản khác đã thấy đăng nhập thành công | `chuongtran@25521049.nt106`, `huyennguyen@25521049.nt106` |
| Server dùng trong lab | `127.0.0.1` |
| SMTP | Port `25`, xác thực bằng email đầy đủ và mật khẩu |
| IMAP | Port `143`, xác thực bằng email đầy đủ và mật khẩu |
| Mã hóa kết nối trong lab | Không TLS trên loopback của cùng máy |

Tại lần kiểm tra trước, tên domain và FQDN chưa phân giải được bằng DNS. Tạo domain trong MDaemon không tự tạo bản ghi DNS cho Windows. Các bài dùng trực tiếp `127.0.0.1`, không cần sửa hosts/DNS cho mô hình cùng máy này. Không áp dụng nguyên cấu hình không TLS cho triển khai qua Internet.

Mật khẩu do người dùng cung cấp trước đó đã đăng nhập được. Không hard-code mật khẩu trong ứng dụng. Người dùng nhập mật khẩu nguyên bản, thư viện tự xử lý giao thức.

## Lỗi Outlook và Telnet đã giải quyết

### Thêm tài khoản Outlook

Máy ban đầu chạy New Outlook, trong khi hình của lab sử dụng Outlook classic. Đã hướng dẫn người dùng dùng Outlook classic và cấu hình IMAP thủ công:

- Incoming: `127.0.0.1`, port `143`, encryption `None`.
- Outgoing: `127.0.0.1`, port `25`, encryption `None`.
- Username: email đầy đủ, ví dụ `longnguyen@25521049.nt106`.
- Bỏ chọn SPA; bật SMTP authentication và dùng thông tin giống incoming server.

Người dùng xác nhận đã thêm tài khoản và tạo thêm các tài khoản khác thành công.

### SMTP AUTH LOGIN thất bại

Đã kiểm tra log `C:\MDaemon\Logs\MDaemon-2026-11-27-SMTP-(in).log` có các phiên ngày 28/11/2026. Ở bước username, các phiên lỗi chỉ gửi ký tự điều khiển `0x16` (Ctrl+V), không gửi chuỗi Base64. Server ghi `Full email address required`, sau đó trả `535 5.7.8 Authentication failed`.

Cách khắc phục: dán bằng menu thanh tiêu đề Command Prompt → Edit → Paste, hoặc Ctrl+Shift+V trong Windows Terminal. Tránh Ctrl+V trong cửa sổ đã gặp lỗi. Log cũng cho thấy Backspace có thể bị truyền thành ký tự điều khiển; nên dán từng dòng đúng và mở phiên mới nếu nhập sai thông tin xác thực.

Quy trình đúng:

1. `telnet 127.0.0.1 25`.
2. `EHLO 25521049.nt106`.
3. `AUTH LOGIN`.
4. Chờ `334 VXNlcm5hbWU6`, gửi Base64 của email đầy đủ.
5. Chờ `334 UGFzc3dvcmQ6`, gửi Base64 của mật khẩu.
6. Thành công: `235 2.7.0 Authentication successful`.
7. Tiếp tục `MAIL FROM`, `RCPT TO`, `DATA`, nội dung thư, dấu chấm trên dòng riêng, `QUIT`.

Assistant đã thử lại xác thực đúng quy trình và thành công. Người dùng xác nhận đã khắc phục được lỗi.

### IMAP qua Telnet

Đã hướng dẫn đăng nhập vào tài khoản nhận thư bằng port `143`, dùng các lệnh có nhãn như `a1`, `a2`:

```text
a1 LOGIN "email-day-du" "mat-khau-nguyen-ban"
a2 LIST "" "*"
a3 SELECT INBOX
a4 SEARCH ALL
a5 FETCH 1:* (BODY.PEEK[HEADER.FIELDS (FROM TO SUBJECT DATE)])
a6 FETCH 3 BODY.PEEK[]
a7 LOGOUT
```

Thay email, mật khẩu và số thứ tự thư bằng giá trị thực tế. IMAP `LOGIN` này không yêu cầu tự mã hóa Base64. Chỉ FETCH khi Inbox có thư.

## Yêu cầu mới nhất và trạng thái code

Người dùng đã tự paste code Bài 1, Bài 2 và chạy thử. Sau đó yêu cầu:

- Bài 1 gần như giữ nguyên; kiểm tra luồng cơ bản và khác biệt với PDF.
- Bài 2 chỉ cần giống PDF, không cần hiển thị nội dung thư.
- Bài 3 đơn giản như ghép phần gửi của Bài 1 với phần nhận của Bài 2.
- Giữ chức năng cốt lõi, code ngắn và dễ hiểu; không tự bổ sung tính năng phức tạp.

Đã đối chiếu trang 11–14 và xem hình giao diện trang 13 trong PDF gốc. Bài 2 có danh sách ba cột, Total và Recent. Bài 3 yêu cầu đăng nhập, duyệt mail, gửi mail đơn giản; không bắt buộc trả lời thư hay quản lý bản nháp.

### Bài 1

- Giữ nguyên xử lý gửi trong `Lab05_25521049/Bai1.cs`.
- Chỉ bỏ các `using` thừa và thêm `UseSystemPasswordChar = true` ở Designer để che mật khẩu.
- Gửi qua `System.Net.Mail.SmtpClient`, `127.0.0.1:25`, `NetworkCredential`.
- Khác mẫu PDF: dùng `SendMailAsync` thay `Send`, `IsBodyHtml = false` thay `true`, thêm UTF-8, kiểm tra đầu vào và thông báo lỗi/thành công. Đây là các khác biệt được giữ có chủ ý; ô nội dung đang dùng để soạn văn bản thường.
- Mật khẩu không Trim để giữ nguyên ký tự người dùng nhập.

### Bài 2

- `Bai2.cs` còn constructor thiết lập ListView và một sự kiện `btn_load_Click`.
- Các bước: kết nối IMAP → đăng nhập → mở Inbox chỉ đọc → vòng `for` lấy từng thư theo chỉ số như PDF → thêm ba cột → ngắt kết nối.
- Dùng `await` để chờ mạng mà không đứng giao diện; tạm khóa form trong lúc tải. `try/catch/finally` báo lỗi và mở lại form.
- Designer đã bỏ ô nội dung và nhãn nội dung, mở rộng danh sách thư, thêm `Recent` như hình PDF.
- Không còn `SearchQuery`, UID, lưu nội dung vào `Tag`, chuyển HTML hay sự kiện chọn thư.
- `Recent` là giá trị IMAP `inbox.Recent`, không phải tổng số thư chưa đọc.

### Bài 3

- Toàn bộ xử lý nằm trong `Bai3.cs`; giao diện trong `Bai3.Designer.cs`.
- Đã xóa `Bai3MailService.cs` và bỏ khai báo Compile tương ứng khỏi csproj.
- Giao diện đơn giản: email, mật khẩu, Đăng nhập/Tải lại, Đăng xuất, tab Hộp thư đến, tab Gửi thư.
- `SetLoggedIn(bool)` bật/tắt các ô đăng nhập và các tab. Khi đăng nhập thành công, ô email/mật khẩu được khóa; nút Đăng nhập đổi thành Tải lại.
- `btn_login_Click`: nhận thư tương tự Bài 2. Thêm nội dung văn bản vào `ListViewItem.Tag`; thư chỉ có HTML được đổi thành text bằng `HtmlToText`.
- `lv_mail_SelectedIndexChanged`: lấy nội dung từ `Tag` để hiện vào ô đọc thư.
- `btn_send_Click`: dùng `System.Net.Mail.SmtpClient` giống Bài 1, lấy người gửi và mật khẩu từ phần đăng nhập. Kiểm tra ô trống; `MailAddress` kiểm tra địa chỉ, lỗi được báo bằng MessageBox.
- `btn_logout_Click`: xóa mật khẩu, danh sách thư, nội dung đọc và các ô soạn; khóa tab gửi/đọc.
- Đã bỏ trả lời thư, header threading, soạn mới, hỏi bỏ bản nháp, lớp dữ liệu/dịch vụ, bộ chạy tác vụ chung, cancellation token, thanh trạng thái và SplitContainer.
- Mật khẩu chỉ nằm trong ô nhập được che, không ghi xuống đĩa. Nội dung soạn được giữ sau gửi để người dùng dễ xem lại; đăng xuất sẽ xóa nội dung đó.
- Vẫn có xử lý lỗi, khóa thao tác khi đang chạy mạng, kiểm tra form đã đóng trước khi cập nhật giao diện sau khi tải/gửi.

`Program.cs` và form điều hướng `Lab5` giữ nguyên. Vẫn dùng .NET Framework 4.7.2, MailKit 5.0.0, MimeKit.Core 5.0.0; không thêm dependency.

## Build và kiểm tra bản rút gọn

Build Debug thành công bằng:

```powershell
& 'C:\Program Files (x86)\Microsoft Visual Studio\18\BuildTools\MSBuild\Current\Bin\MSBuild.exe' 'Lab05_25521049\Lab05_25521049.csproj' /t:Build /p:Configuration=Debug /v:minimal /nologo
```

Đã kiểm tra:

- Bài 2 không còn ô nội dung, ListView có ba cột; đăng nhập MDaemon thật và tải lại thành công, đọc 6 thư tại thời điểm kiểm tra.
- Bài 3 đăng nhập MDaemon thật, tải Inbox, chọn thư có nội dung, tải lại thành công.
- Gửi bị khóa trước đăng nhập và sau đăng xuất; được bật sau đăng nhập. Đăng xuất xóa mật khẩu và dữ liệu hộp thư.
- Bài 1 và Bài 3 gửi thành công qua SMTP giả lập trên loopback; kiểm tra người gửi/nhận và tiếng Việt trong tiêu đề/nội dung.
- SMTP từ chối người nhận: Bài 3 báo lỗi và giữ nội dung đang soạn.
- Bài 1 che mật khẩu. Đã render giao diện Bài 2 và hai tab của Bài 3.

Test harness tạm: `C:\Users\longlong\AppData\Local\Temp\lab05-simple-check`. Harness dùng bản sao source, chỉ đổi SMTP sang port 25252 và thay MessageBox bằng hàm ghi nhận thông báo để kiểm tra tự động, tránh vướng hộp thoại modal. IMAP vẫn đọc MDaemon thật ở port 143. Không thêm harness vào project. Harness đọc mật khẩu từ `note.ini`, không in hoặc sao chép giá trị đó vào báo cáo.

Trong lúc kiểm tra, Bài 3 và Designer từng bị ghi lại thành bản cũ từ bên ngoài. Đã lưu bản bị ghi lại ở `lab05-simple-check/before-restore`, khôi phục bản rút gọn, đối chiếu cả sáu file code/Designer với source đã kiểm tra và build thành công lần cuối. Nếu Visual Studio hỏi reload file thay đổi bên ngoài, chọn Reload để tránh lưu đè lại bản cũ.

Không gửi thư thử vào hộp thư thật trong session rút gọn. Việc gửi/nhận đầu cuối trên MDaemon qua giao diện vẫn cần chạy thử trực tiếp. Test harness cũ trong `lab05-bai3-check` dành cho phiên bản nhiều chức năng trước đây, không còn phù hợp với source mới.

## Cách đọc code và chạy thử

1. Đọc `Bai1.cs`, bắt đầu từ `btn_send_Click` để hiểu gửi SMTP.
2. Đọc `Bai2.cs`, bắt đầu từ `btn_load_Click` để hiểu nhận IMAP.
3. Đọc `Bai3.cs`: `SetLoggedIn` → `btn_login_Click` → sự kiện chọn thư → `btn_send_Click` → đăng xuất. Phần nhận/gửi cố ý viết giống hai bài đầu để dễ đối chiếu.
4. File `.Designer.cs` chỉ thiết lập control và bố cục, chưa cần đọc từng dòng khi học luồng gửi/nhận.
5. Mở solution, bật MDaemon, F5 và chọn bài cần chạy.
6. Với Bài 3: đăng nhập → chọn thư ở tab Hộp thư đến → chuyển tab Gửi thư → nhập người nhận/tiêu đề/nội dung → Gửi thư.
7. Kiểm tra thư bằng Outlook hoặc đăng xuất và đăng nhập tài khoản nhận. Nút Tải lại cập nhật Inbox.

Chưa tạo báo cáo hoặc đóng gói bài nộp. PDF yêu cầu source code và báo cáo tóm lược với ảnh chụp/mô tả từng bài; tên bài nộp theo hướng dẫn hiện tại của lớp. Khi chụp ảnh, không để lộ mật khẩu.
