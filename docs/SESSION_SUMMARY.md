# Bàn giao session Lab 5 Lập trình mạng căn bản

Cập nhật theo session đến ngày 02/12/2026. Người dùng đang làm Lab 5 môn NT106 về gửi và nhận email trong C#. Đã thiết lập MDaemon, sử dụng Outlook, thực hành SMTP/IMAP qua Telnet, thực hiện Bài 1 và Bài 2. Bài 3 đã được assistant triển khai trực tiếp trong project và kiểm tra. Tài liệu này dùng để tiếp tục ở session mới; không chứa mật khẩu.

## Bắt đầu session mới

1. Đọc tài liệu này, sau đó kiểm tra code hiện có trước khi chỉnh sửa.
2. Hỏi hoặc tiếp nhận yêu cầu tiếp theo của người dùng; chưa có yêu cầu triển khai thêm chức năng ngoài Bài 3.
3. Nếu người dùng cần chạy thử, mở solution, đảm bảo MDaemon chạy, nhấn F5 và chọn Bài 3 trên form `Lab5`.
4. Nếu chuẩn bị báo cáo, cần người dùng kiểm tra gửi/nhận giữa các tài khoản trên giao diện và chụp màn hình. Chưa tạo báo cáo hoặc đóng gói bài nộp trong session này.

Người dùng trao đổi bằng tiếng Việt, muốn hướng dẫn từng bước phù hợp sinh viên khi hỏi “hướng dẫn”; riêng Bài 3 đã yêu cầu assistant làm trực tiếp. Giữ cấu trúc và các bài người dùng đã viết khi tiếp tục sửa code.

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

## Trạng thái code hiện tại

Các đường dẫn sau tương đối với workspace:

| File | Vai trò |
| --- | --- |
| `Lab05_25521049\Program.cs` | Khởi động `Application.Run(new Lab5())` |
| `Lab05_25521049\Lab5.cs` và `.Designer.cs` | Form điều hướng, ba nút mở `Bai1`, `Bai2`, `Bai3` |
| `Lab05_25521049\Bai1.cs` và `.Designer.cs` | Form gửi thư đã được người dùng làm theo hướng dẫn |
| `Lab05_25521049\Bai2.cs` và `.Designer.cs` | Form đọc thư đã có trong project |
| `Lab05_25521049\Bai3.cs` | Trạng thái đăng nhập và các sự kiện của email client |
| `Lab05_25521049\Bai3.Designer.cs` | Giao diện email client với danh sách thư và hai tab |
| `Lab05_25521049\Bai3MailService.cs` | Dữ liệu thư và các thao tác IMAP/SMTP |
| `Lab05_25521049\packages.config` | Các dependency đã cài, gồm MailKit 5.0.0 và MimeKit.Core 5.0.0 |

### Bài 1

Người dùng đã xác nhận hoàn thành. Form `Bai1` có `tb_from`, `tb_password`, `tb_to`, `tb_subject`, `rtb_body`, `btn_send`. Dùng `System.Net.Mail.SmtpClient`, `127.0.0.1:25`, `EnableSsl = false`, `NetworkCredential`, `SendMailAsync`. Có kiểm tra trường trống/định dạng email, UTF-8 và xử lý lỗi. Nội dung gửi là văn bản thường.

### Bài 2

Code hiện có dùng MailKit để đăng nhập IMAP `127.0.0.1:143`, `SecureSocketOptions.None`, mở Inbox chỉ đọc, tìm UID bằng `SearchQuery.All`, tải từng thư và hiển thị ba cột ListView. Nội dung được lưu trong `ListViewItem.Tag` để chọn dòng và đọc ngay. Thư HTML được chuyển thành văn bản bằng `HtmlToText`. Giao diện dùng `tb_email`, `tb_password`, `btn_load`, `lbl_total`, `lv_mail`, `rtb_body`.

### Bài 3

Đã triển khai trực tiếp theo yêu cầu “bây giờ bạn làm bài 3 cho tôi”. Có:

- Đăng nhập và tải Inbox; đăng xuất để chuyển tài khoản.
- ListView gồm tiêu đề, người gửi, thời gian; chọn thư để đọc.
- Nút tải lại hộp thư, số lượng thư và trạng thái thao tác.
- Tab soạn thư: một người nhận, tiêu đề, nội dung, gửi thư và soạn mới.
- Nút trả lời: điền người nhận/tiêu đề và thiết lập `In-Reply-To`, `References`.
- Kiểm tra dữ liệu nhập; giữ bản nháp khi gửi thất bại; hỏi trước khi bỏ bản nháp.
- Thao tác mạng bất đồng bộ, không cho thao tác mạng chồng nhau, hủy khi đóng form và giới hạn thời gian chờ.
- Không ghi mật khẩu xuống đĩa; xóa ô mật khẩu sau đăng nhập và bỏ tham chiếu thông tin phiên khi đăng xuất/đóng form.

Chi tiết kỹ thuật cần giữ khi sửa:

- `Bai3MailService` có host/port mặc định localhost và có thể truyền port khác để kiểm tra với server giả lập.
- Đọc toàn bộ thư rồi lưu DTO `Bai3Email` với các chuỗi cần hiển thị; không giữ `MimeMessage` hoặc kết nối lâu dài. Mỗi lần tải lại tạo kết nối mới.
- SMTP dùng API MailKit **5.0**: `client.SendAsync(new SendRequest(message), token)`, kiểm tra `AcceptedRecipients`/`RejectedRecipients`. Không thay bằng mẫu API phiên bản cũ mà chưa đối chiếu thư viện.
- Sau khi SMTP đã chấp nhận DATA, đóng kết nối bằng Dispose; tránh báo gửi thất bại chỉ vì lỗi QUIT sau khi thư đã được chấp nhận.
- Trong `UpdateControls`, các ô/nút soạn thư được bật/tắt trực tiếp theo trạng thái phiên và busy; chuyển tab cũng gọi cập nhật. Đã kiểm tra nút gửi bị khóa trước đăng nhập và sau đăng xuất.
- Giao diện SplitContainer cần giữ thứ tự khởi tạo/SuspendLayout/ResumeLayout để không tái phát lỗi `SplitterDistance must be between Panel1MinSize and Width - Panel2MinSize`.
- Đã thêm ba file Bài 3 vào csproj và nối `button3.Click` tới `button3_Click` trong form `Lab5`.

Phạm vi Bài 3 hiện tại: email client đơn giản cho lab, nội dung văn bản; HTML chuyển thành text. Chưa có xử lý đính kèm, quản lý nhiều thư mục, tự lưu bản sao vào Sent hoặc lưu tài khoản qua lần mở ứng dụng. Các chức năng này chưa được người dùng yêu cầu. Tải toàn bộ thư phù hợp hộp thư nhỏ của lab.

## Build và kiểm tra đã thực hiện

Build Debug thành công bằng MSBuild đã cài:

```powershell
& 'C:\Program Files (x86)\Microsoft Visual Studio\18\BuildTools\MSBuild\Current\Bin\MSBuild.exe' 'Lab05_25521049\Lab05_25521049.csproj' /t:Build /p:Configuration=Debug /v:minimal /nologo
```

Chạy lệnh từ workspace. File thực thi nằm ở `Lab05_25521049\bin\Debug\Lab05_25521049.exe`.

Các kiểm tra cuối cùng đều qua:

- Kiểm tra địa chỉ email hợp lệ và loại bỏ đầu vào sai, danh sách nhiều địa chỉ, chuỗi xuống dòng.
- Gửi SMTP tới server giả lập trên loopback: kiểm tra nội dung tiếng Việt, người gửi/nhận và header trả lời.
- Server giả lập từ chối người nhận hoặc mật khẩu sai phải báo lỗi; hủy thao tác được hỗ trợ.
- Khởi tạo/render form và kiểm tra bố cục ở kích thước tối thiểu.
- Đăng nhập **MDaemon thật** bằng tài khoản chính, đọc được **6 thư tại thời điểm kiểm tra**; số lượng này không phải giá trị cố định.
- Chọn thư hiển thị nội dung, chuẩn bị trả lời, tải lại Inbox, đăng xuất xóa dữ liệu phiên và khóa chức năng gửi.

Không gửi thư thử vào hộp thư thật bằng công cụ trong giai đoạn kiểm tra Bài 3. Phần SMTP đã kiểm tra qua server giả lập; việc xác nhận gửi/nhận đầu cuối trên MDaemon qua giao diện vẫn là bước người dùng có thể làm khi chạy thử.

Test harness và ảnh render tạm nằm ở `C:\Users\longlong\AppData\Local\Temp\lab05-bai3-check` (`SmokeTests.cs`, `SmokeTests.exe`, `Bai3-preview.png`). Đây là file tạm, không được thêm vào project và có thể bị hệ thống dọn. Test harness đọc thông tin đăng nhập từ `note.ini`; không sao chép thông tin nhạy cảm ra báo cáo.

## Thao tác chạy thử và chuẩn bị báo cáo

1. Mở solution trong Visual Studio và bật MDaemon.
2. F5 → Bài 3 → đăng nhập tài khoản đầy đủ.
3. Chọn một thư để kiểm tra nội dung.
4. Mở tab Soạn thư, gửi đến một tài khoản khác đã tạo trên MDaemon.
5. Kiểm tra thư ở Outlook hoặc đăng xuất/chuyển sang tài khoản nhận trên Bài 3 rồi tải lại.
6. Thử trả lời và kiểm tra ở tài khoản ban đầu.
7. Chụp giao diện đăng nhập, danh sách/chi tiết thư và kết quả gửi/nhận cho báo cáo. Không đưa mật khẩu vào ảnh.

Yêu cầu cuối PDF là nộp source code và báo cáo tóm lược với ảnh chụp/mô tả từng bài. Tên file nộp và cách chia nhóm nên theo hướng dẫn hiện tại của lớp; tài liệu PDF gốc dùng mẫu từ năm học cũ.
