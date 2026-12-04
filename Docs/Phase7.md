# Giai đoạn 7 — Kế hoạch nghiệm thu
Tất cả kiểm thử runtime bên dưới: NOT RUN. Không có SDK/SQL Server trong môi trường tạo ZIP.

| ID | Kiểm thử | Kết quả mong đợi |
|---|---|---|
| 01 | dotnet restore/build/publish Release | Không lỗi |
| 02 | Đăng ký, đăng nhập, đăng xuất | Cookie và phân quyền đúng |
| 03 | User/khách truy cập Admin và POST trực tiếp | Từ chối |
| 04 | POST thiếu antiforgery token | HTTP 400 |
| 05 | CRUD danh mục, BĐS, lọc, phân trang | Dữ liệu và UI đúng |
| 06 | Ảnh đại diện: thêm, thay, xóa, bỏ chọn | DB và file đúng |
| 07 | Album: 10 ảnh, ảnh thứ 11, sai định dạng, >2MB | Giới hạn được thực thi |
| 08 | Album: sửa thứ tự, xóa, ID thuộc BĐS khác | Đúng thứ tự, từ chối ID sai |
| 09 | Tài khoản: khóa, đổi quyền, tự khóa | Cookie bị thu hồi; tự khóa bị chặn |
| 10 | Tiện ích: thêm/sửa/ẩn/gán; giá bán không giảm tự động | Lưu đúng DB |
| 11 | Giỏ hàng, yêu thích, đặt mua | Không đặt trùng BĐS |
| 12 | Xác nhận đơn, nhận cọc, hoàn thành | Trạng thái đơn/BĐS đồng bộ |
| 13 | Hủy đơn chưa cọc, hủy đơn đã cọc | Giải phóng giữ chỗ hoặc từ chối |
| 14 | Hai người mua đồng thời | Chỉ một đơn thành công |
| 15 | Báo cáo | Khớp SQL, chỉ đơn hoàn thành tính giá trị |
| 16 | Desktop 1440, tablet 768, mobile 375 | Không tràn trang, thao tác được |
| 17 | Deploy Somee, upload, deploy lại | Ảnh vẫn tồn tại, quyền ghi đúng |
| 18 | Lỗi DB, file không hợp lệ, empty state | Thông báo phù hợp, không lộ bí mật |

Lưu ảnh minh chứng tại Docs/Evidence/Phase7. Chỉ đánh PASS sau khi chạy thực tế.
