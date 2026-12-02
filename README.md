## CÁC CLASS
- FIGHTER:
Base skill: Dagger có thể đâm xuyên Enemy

-Archer:
Base skill: Bắn từng mũi tên, khi đủ 6 lần bắn cho phép bắn 1 skill đặc biệt cho phép bắn ra 5 mũi tên theo hình quạt rồi đẩy lùi những kẻ địch trúng phải.

-Mage:
Base skill: Bắn quả cầu phép về phía địch với vùng ảnh hưởng lớn tất cả kẻ địch đứng trong đó đều bị dính dmg.

## CƠ CHẾ ENEMY

Baby Alien – Enemy cơ bản
Vai trò: Enemy thông thường.
- HP: 3 + 2 / wave
- Contact damage: 1 + 0.6 / wave
- Speed: 250 ± 50
- Knockback resistance: 0%
Hành vi:
- Liên tục đuổi theo Player.
- Gây sát thương khi chạm Player.
Đây là loại Enemy cơ bản nhất, khá tương đồng với Enemy.cs bạn đang có. 
unpacked.wiki

Charger – Enemy lao nhanh
Vai trò: Enemy gây áp lực bằng những đợt tăng tốc.
- HP: 4 + 2.5 / wave
- Contact damage: 1 + 0.85 / wave
- Speed: 400
- Knockback resistance: 80%
Hành vi:
- Đuổi theo Player.
- Khi đủ gần, có giai đoạn chuẩn bị 0.4 giây.
- Sau đó tăng thêm 500 tốc độ trong 0.75 giây.
- Thời gian giữa các lần lao khoảng 1.73–1.9 giây.
Đây là một ví dụ tốt để nghiên cứu cách tạo hành vi riêng biệt cho Enemy. 
unpacked.wiki

Chaser – Enemy tốc độ cao
Vai trò: Enemy nhanh, tạo áp lực bằng số lượng.
- HP: 1 + 1 / wave
- Contact damage: 1 + 0.6 / wave
- Speed: 380
- Knockback resistance: 0%
Hành vi:
- Luôn đuổi theo Player.
- Không có cơ chế đặc biệt phức tạp.
- Nguy hiểm chủ yếu nhờ tốc độ và số lượng. 
  unpacked.wiki
Healer – Enemy hỗ trợ










Vai trò: Hỗ trợ những Enemy khác.
- HP: 10 + 8 / wave
- Contact damage: 1 + 0.85 / wave
- Speed: 400
- Knockback resistance: 0%


Hành vi:
- Di chuyển lang thang trong đấu trường.
- Khi một Enemy bị thương đi vào vùng ảnh hưởng, Healer hồi 100 HP + 10 HP mỗi wave.
- Mỗi Enemy chỉ được hồi một lần cho mỗi lần đi vào vùng ảnh hưởng. 
  unpacked.wiki
Spawner – Enemy tạo thêm Enemy










Vai trò: Tạo thêm áp lực bằng cách sinh Enemy khác.
- HP: 10 + 1 / wave
- Contact damage: 1 + 0.85 / wave
- Speed: 120
- Knockback resistance: 70%