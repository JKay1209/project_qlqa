# Bộ Công Cụ Kiểm Thử & Giám Sát Hệ Thống (Giai đoạn 4)

Để đảm bảo máy chủ TCP (`Server`) vận hành ổn định dưới tải cao, chống chịu được các hành vi tấn công phổ biến và dễ dàng theo dõi sức khỏe theo thời gian thực, hệ thống được bổ sung bộ ba công cụ dòng lệnh phát triển trên nền tảng **.NET 10 (C# Console Application)**. Các công cụ này giao tiếp trực tiếp với `Server` qua cổng TCP `9000`, đồng thời tái sử dụng cơ chế mã hóa **AES-256-GCM** từ thư viện dùng chung `Shared` (`PacketCodec`) để đảm bảo tính đồng bộ và bảo mật gói tin.

---

## 1. StressTester (Task 28) — Kiểm thử chịu tải & độ trễ

`StressTester` là công cụ mô phỏng tải cao, cho phép đánh giá khả năng xử lý đồng thời và sự ổn định bộ nhớ của `Server` khi có nhiều kết nối cùng lúc. Công cụ được xây dựng bằng `TcpClient` kết hợp `Task.WhenAll` để khởi tạo hàng loạt kết nối song song qua nhiều vòng lặp (`rounds`), sử dụng `Stopwatch` nhằm đo đạc chính xác độ trễ trung bình và độ trễ cực đại (`Avg / Max Latency`).

Mỗi client ảo sẽ mã hóa thông điệp `PING` thông qua `Shared.Protocol.PacketCodec` (tạo chuỗi chuẩn `QL1|...`), gửi lên `Server` và chờ giải mã phản hồi `PONG`, từ đó thống kê tỷ lệ kết nối thành công, thất bại cũng như hiệu năng phản hồi của vòng lặp `Socket.Select()`.

## 2. AttackSimulator (Task 37) — Giả lập tấn công & kiểm chứng phòng thủ

`AttackSimulator` đóng vai trò kiểm thử các lớp bảo vệ của `TcpSocketServer` trước các kịch bản tấn công mạng phổ biến. Khác với hai công cụ còn lại, `AttackSimulator` không sử dụng thư viện `Shared` mà dùng `TcpClient` và `StreamWriter` để gửi trực tiếp các kết nối và gói tin thô nhằm mô phỏng hành vi bất thường từ bên ngoài với ba chế độ:

- **Connection Flood:** Mở đồng thời 60 kết nối tới `Server` để kiểm chứng cơ chế giới hạn kết nối theo IP (`ConnectionLimiter`).
- **Bad Packet Flood:** Gửi liên tiếp các gói tin sai định dạng `Magic/version` để xác minh `Server` đếm đủ ngưỡng vi phạm (`5/5`) và tự động đưa IP vào danh sách chặn (`IpBanList`).
- **Zombie / Slowloris:** Mở các kết nối và giữ im lặng hoàn toàn trong 18 giây để kiểm tra tiến trình dọn dẹp kết nối treo (`SweepIdleSessions`) tự động ngắt sau 15 giây.

## 3. ServerMonitor (Task 36) — Giám sát trạng thái thời gian thực

`ServerMonitor` là công cụ theo dõi sức khỏe `Server` liên tục theo thời gian thực. Được viết bằng `TcpClient` kết hợp `System.Diagnostics.Process` và `Shared.Protocol.PacketCodec`, công cụ thực hiện chu kỳ kiểm tra mỗi 2 giây bằng cách gửi gói `PING` đã mã hóa và đo thời gian phản hồi `PONG`.

Dựa trên kết quả thu được, `ServerMonitor` hiển thị trực quan trạng thái **ONLINE / OFFLINE**, độ trễ mạng (`ms`), tổng số lượt kiểm tra thành công/thất bại, thời gian hoạt động của phiên giám sát, đồng thời truy xuất trực tiếp dung lượng **RAM (`WorkingSet64`)** mà tiến trình `Server` đang tiêu thụ trên máy chủ.

---

## Sơ đồ kiến trúc & luồng liên kết

```mermaid
flowchart TB
    subgraph Tools["Bộ Công Cụ Kiểm Thử & Giám Sát (.NET 10 Console)"]
        direction LR
        ST["<b>StressTester (Task 28)</b><br/>Mô phỏng N client x M vòng đồng thời<br/>Đo Avg / Max Latency bằng Stopwatch"]
        AS["<b>AttackSimulator (Task 37)</b><br/>Giả lập Connection Flood, Bad Packet<br/>& Zombie/Slowloris bằng gói thô"]
        SM["<b>ServerMonitor (Task 36)</b><br/>Ping định kỳ mỗi 2s (ONLINE/OFFLINE)<br/>Theo dõi Latency & RAM tiến trình Server"]
    end

    subgraph SH["Thư Viện Dùng Chung (Shared)"]
        PC["<b>PacketCodec (AES-256-GCM)</b><br/>Mã hóa & giải mã gói tin chuẩn QL1|..."]
    end

    subgraph SV["Máy Chủ TCP (Server - Port 9000)"]
        direction TB
        L1["<b>Lớp Phòng Thủ</b><br/>IpBanList & ConnectionLimiter"]
        L2["<b>Lớp Xử Lý Mạng</b><br/>Socket.Select(), Channel(1000) & Kiểm tra Magic"]
        L3["<b>Lớp Duy Trì & Phản Hồi</b><br/>SweepIdleSessions (15s) & Heartbeat (PING/PONG)"]
        L1 --> L2 --> L3
    end

    ST -->|"Mã hóa PING"| PC
    SM -->|"Mã hóa PING"| PC
    PC -->|"Gửi gói hợp lệ"| L1

    AS -->|"Tấn công trực tiếp (gói thô)"| L1

    L3 -->|"Trả PONG mã hóa"| PC
    PC -->|"Giải mã PONG"| ST
    PC -->|"Giải mã PONG"| SM
```