# 🎥 Hướng dẫn Đầy Đủ: Video URL & Streaming

## 📌 Tóm Tắt Nhanh

CineStream hỗ trợ **3 cách** để lưu trữ và phát video phim:

| Cách | URL Format | Ưu điểm | Nhược điểm |
|------|-----------|--------|-----------|
| **Local File** | `file:///C:/Videos/movie.mp4` | ✅ Nhanh, không cần internet | ❌ Chỉ làm việc cùng máy |
| **Server cục bộ** | `http://localhost:3000/video.mp4` | ✅ Chia sẻ trong LAN | ❌ Phải có server khác |
| **Online** | `https://example.com/video.mp4` | ✅ Chia sẻ công khai | ❌ Cần bandwidth tốt |

---

## 🔴 **CÁCH 1: Video từ Máy Tính Cục Bộ (Local File)**

### Khi nào dùng?
- 🏠 Phát triển/Testing ở nhà
- 💻 Video chỉ muốn xem cá nhân
- 📁 Video lưu ở ổ cứng máy tính

### Cách nhập URL

#### Windows:
```
file:///C:/Videos/movie.mp4
file:///D:/Films/avatar.mp4
file:///E:/My Videos/phim-yeu-thich.mkv
```

**Lưu ý:**
- Dùng `file:///` (3 dấu gạch chéo)
- Dùng `/` không phải `\` (thậm chí trên Windows)
- Đường dẫn phải chính xác, có chứa file thực sự
- Hỗ trợ định dạng: MP4, WebM, Ogg, MKV (nếu browser hỗ trợ)

#### macOS/Linux:
```
file:///home/user/Videos/movie.mp4
file:///Users/user/Movies/film.mp4
file:///mnt/media/videos/movie.mp4
```

### Ví dụ Thực Tế

1. **Tìm file video:**
   ```
   C:\Users\San\Videos\Avengers_Endgame.mp4
   ```

2. **Chuyển thành URL:**
   ```
   file:///C:/Users/San/Videos/Avengers_Endgame.mp4
   ```

3. **Nhập vào form CineStream:**
   - Mở form "Thêm phim" hoặc "Chỉnh sửa"
   - Paste vào field "▶️ Đường dẫn Video Phim"
   - Click "✅ Tạo phim"

### Troubleshooting

**❌ Lỗi: "Không thể tải video"**
- [ ] Kiểm tra đường dẫn file có chính xác không
- [ ] Định dạng file có được browser hỗ trợ không?
- [ ] File có tồn tại trên ổ cứng không?
- [ ] Thử mở file trực tiếp trong browser (paste URL vào address bar)

**❌ Lỗi: "CORS error" (Cross-Origin)**
- Loại này không xảy ra với `file://` protocol
- Nếu gặp: đổi sang Server cục bộ (Cách 2)

---

## 🟡 **CÁCH 2: Video từ Server Cục Bộ (Local Server)**

### Khi nào dùng?
- 🌐 Chia sẻ video với máy khác cùng mạng (LAN)
- 🖥️ Có server media riêng (NAS, Plex, Jellyfin)
- 🔄 Muốn upload video từ file manager
- 📱 Phát từ mobile device cùng WiFi

### Setup Server Media (Nhanh nhất: Python)

#### Bước 1: Chuẩn bị thư mục video
```
C:\MediaServer\videos\
  ├── movie1.mp4
  ├── movie2.mp4
  └── film.mkv
```

#### Bước 2: Chạy Python HTTP Server (Port 8000)
```bash
# Chuyển tới thư mục chứa video
cd C:\MediaServer\videos

# Python 3
python -m http.server 8000

# Hoặc Python 2
python -m SimpleHTTPServer 8000
```

Kết quả:
```
Serving HTTP on 0.0.0.0 port 8000 ...
```

#### Bước 3: Tìm IP máy
```bash
# Windows
ipconfig
# Tìm dòng: IPv4 Address: 192.168.x.x

# Mac/Linux
ifconfig
hostname -I
```

#### Bước 4: Nhập URL vào CineStream
```
http://192.168.1.100:8000/movie1.mp4
http://localhost:8000/movie1.mp4
```

### Ví dụ Chi Tiết

**Giả sử:**
- IP máy: `192.168.1.100`
- Server chạy port: `8000`
- File video: `avatar.mp4`

**URL:** 
```
http://192.168.1.100:8000/avatar.mp4
```

**Từ máy khác cùng mạng (Desktop/Phone):**
```
http://192.168.1.100:8000/avatar.mp4  ✅ Works
```

**Từ internet (ngoài mạng):**
```
http://192.168.1.100:8000/avatar.mp4  ❌ Không work
```
(Cần setup Port Forwarding hoặc VPN)

### Setup Server Tốt Hơn (Node.js)

#### Bước 1: Cài Node.js
Download từ: https://nodejs.org

#### Bước 2: Tạo file `server.js`
```javascript
const http = require('http');
const fs = require('fs');
const path = require('path');
const url = require('url');

const PORT = 3000;
const VIDEO_DIR = './videos';

const server = http.createServer((req, res) => {
  // CORS headers
  res.setHeader('Access-Control-Allow-Origin', '*');
  res.setHeader('Access-Control-Allow-Methods', 'GET');
  
  // Parse URL
  const pathname = url.parse(req.url).pathname;
  const filePath = path.join(VIDEO_DIR, pathname);
  
  // Security: prevent directory traversal
  if (!filePath.startsWith(path.resolve(VIDEO_DIR))) {
    res.writeHead(403);
    res.end('Forbidden');
    return;
  }
  
  // Check file exists
  fs.stat(filePath, (err, stats) => {
    if (err) {
      res.writeHead(404);
      res.end('Not Found');
      return;
    }
    
    // Stream video with range support (seek)
    const range = req.headers.range;
    if (range) {
      const parts = range.replace(/bytes=/, '').split('-');
      const start = parseInt(parts[0], 10);
      const end = parts[1] ? parseInt(parts[1], 10) : stats.size - 1;
      const chunksize = end - start + 1;
      
      res.writeHead(206, {
        'Content-Range': `bytes ${start}-${end}/${stats.size}`,
        'Accept-Ranges': 'bytes',
        'Content-Length': chunksize,
        'Content-Type': 'video/mp4'
      });
      fs.createReadStream(filePath, { start, end }).pipe(res);
    } else {
      res.writeHead(200, {
        'Content-Length': stats.size,
        'Content-Type': 'video/mp4'
      });
      fs.createReadStream(filePath).pipe(res);
    }
  });
});

server.listen(PORT, () => {
  console.log(`✅ Video server chạy tại http://localhost:${PORT}`);
  console.log(`📁 Thư mục video: ${path.resolve(VIDEO_DIR)}`);
});
```

#### Bước 3: Chạy Server
```bash
node server.js
# ✅ Video server chạy tại http://localhost:3000
```

#### Bước 4: Nhập URL
```
http://localhost:3000/avatar.mp4
http://192.168.1.100:3000/avatar.mp4  (từ máy khác)
```

### CORS Issue (Khi gặp)

**Lỗi:**
```
Access to XMLHttpRequest at 'http://...' from origin 'http://localhost:5000' 
has been blocked by CORS policy
```

**Giải pháp:**
Server phải trả về header:
```
Access-Control-Allow-Origin: *
```

Code Node.js ở trên đã có sẵn! ✅

---

## 🟢 **CÁCH 3: Video Online (từ Internet)**

### Khi nào dùng?
- 🌍 Video lưu trên cloud (Google Drive, Dropbox, etc.)
- 📺 Phát từ CDN
- 🔗 Video được chia sẻ công khai
- 💾 Tiết kiệm dung lượng máy tính

### URL Format

#### YouTube (Embed)
```
https://www.youtube.com/embed/VIDEO_ID
```

**Ví dụ:**
```
https://www.youtube.com/embed/dQw4w9WgXcQ
```

#### Vimeo
```
https://vimeo.com/VIDEO_ID
```

#### Google Drive (Public Link)
```
https://drive.google.com/file/d/FILE_ID/preview
```

**Cách tạo:**
1. Upload video lên Google Drive
2. Right-click → Share
3. Chọn "Anyone with the link"
4. Copy link

**URL sẽ là:**
```
https://drive.google.com/file/d/1A2B3C4D5E/view
```

**Chuyển thành embed:**
```
https://drive.google.com/file/d/1A2B3C4D5E/preview
```

#### Dropbox
```
https://dl.dropboxusercontent.com/s/FILE_ID/video.mp4?dl=1
```

**Lưu ý:** `?dl=1` bắt buộc để force download/stream

#### AWS S3
```
https://my-bucket.s3.amazonaws.com/videos/movie.mp4
```

#### Generic CDN
```
https://cdn.example.com/videos/movie.mp4
https://streaming.service.com/path/to/video.mp4
```

### Video Online Miễn Phí (Test)

```
https://www.w3schools.com/html/mov_bbb.mp4
https://www.w3schools.com/html/mov_bbb.ogg
https://commondatastorage.googleapis.com/gtv-videos-library/sample/BigBuckBunny.mp4
https://commondatastorage.googleapis.com/gtv-videos-library/sample/ElephantsDream.mp4
```

### Best Practices

✅ **Do's:**
- Sử dụng HTTPS (không HTTP)
- Kiểm tra CORS headers
- Dùng định dạng MP4 (được hỗ trợ rộng rãi)
- Test URL trước khi lưu

❌ **Don'ts:**
- Không dùng video có bản quyền
- Không dùng URL có token/session hết hạn
- Không embed video từ trang yêu cầu đăng nhập
- Không dùng URL redirect (phải URL cuối cùng)

### Tính Toán Bandwidth

Nếu muốn chia sẻ online, tính toán:

```
Bitrate × Viewers × Hours/Day = Bandwidth/Day

Ví dụ:
- Video 5 Mbps
- 10 người xem cùng lúc
- 8 giờ/ngày

= 5 Mbps × 10 × 8 = 400 Gb/ngày
```

💡 **Giải pháp:** Dùng HLS (HTTP Live Streaming) hoặc DASH để giảm bandwidth

---

## 🎬 **So Sánh 3 Cách**

| Tiêu chí | Local File | Server cục bộ | Online |
|----------|-----------|---------------|--------|
| **Setup** | 5 phút | 15 phút | 10 phút |
| **Tốc độ** | ⚡⚡⚡ | ⚡⚡ | ⚡ |
| **Chia sẻ LAN** | ❌ | ✅ | ✅ |
| **Chia sẻ Internet** | ❌ | ❌ (cần VPN) | ✅ |
| **Tiết kiệm dung lượng** | ❌ | ❌ | ✅ |
| **Bảo mật** | ✅✅✅ | ✅✅ | ⚠️ |
| **Chi phí** | $0 | $0 | Có thể tính phí |

---

## 🔧 **Advanced: HLS Streaming (Tối ưu)**

HLS = HTTP Live Streaming (phương pháp Netflix, YouTube dùng)

### Chuẩn bị Video thành HLS

```bash
# Cài FFmpeg
# Windows: https://ffmpeg.org/download.html
# Mac: brew install ffmpeg
# Linux: sudo apt-get install ffmpeg

# Chuyển MP4 → HLS
ffmpeg -i input.mp4 \
  -codec:v libx264 -crf 21 \
  -codec:a aac -b:a 128k \
  -hls_time 10 \
  -hls_playlist_type vod \
  -hls_segment_filename "playlist/segment_%03d.ts" \
  playlist/playlist.m3u8
```

### URL HLS
```
http://localhost:3000/playlist/playlist.m3u8
```

### Lợi ích HLS:
- ✅ Adaptive bitrate (tự điều chỉnh chất lượng)
- ✅ Tiết kiệm 70% bandwidth
- ✅ Seek/rewind mượt mà
- ✅ Hỗ trợ trên mọi browser

### Video HTML5 Player hỗ trợ HLS

```html
<video width="100%" controls>
  <source src="http://localhost:3000/playlist.m3u8" type="application/x-mpegURL">
  Trình duyệt không hỗ trợ HLS
</video>
```

---

## 📋 **Checklist: Lựa Chọn Cách Phát**

### Đơn Giản + Nhanh ⚡
```
□ Video lưu máy tính
□ Chỉ xem cá nhân
□ Không cần chia sẻ
→ Dùng: file:///C:/Videos/movie.mp4
```

### Chia sẻ trong LAN 🏠
```
□ Có server riêng
□ Chia sẻ với máy/điện thoại cùng WiFi
□ Video tương đối nhỏ < 5GB
→ Dùng: http://192.168.1.100:8000/video.mp4
```

### Chia sẻ Công Khai 🌐
```
□ Muốn mọi người truy cập
□ Video lưu Cloud/CDN
□ Có bandwidth đủ
→ Dùng: https://cdn.example.com/video.mp4
```

### Production (Lớn) 📊
```
□ Hàng ngàn users
□ Cần chất lượng cao
□ Tiết kiệm bandwidth
→ Dùng: HLS Streaming
```

---

## 🆘 **Troubleshooting Toàn Diện**

### "❌ Không thể tải video"

**Local File:**
```
file:///C:/Videos/movie.mp4
                     ↑
        Kiểm tra đường dẫn
        - Có khoảng trắng trong tên?
        - Ký tự đặc biệt?
        - File thực sự tồn tại?
```

**Solution:**
```bash
# Windows: Chuột phải file → Properties → Copy path
# Chuyển \ thành / trong URL
```

**Server cục bộ:**
```bash
# Kiểm tra server chạy
netstat -an | grep 8000
# hoặc
lsof -i :8000

# Kiểm tra firewall
# Windows Firewall → Allow app
```

**Online:**
```bash
# Test URL trong browser trước
# Nếu có login prompt → không work
# Nếu download file → cần URL stream
```

### "❌ Seek/Rewind không work"

**Nguyên nhân:** Server không hỗ trợ HTTP Range Request

**Solution:**
```javascript
// Node.js server (code ở Cách 2) có support sẵn
// Python server cần bổ sung

from http.server import HTTPServer, RangeRequestHandler

# Hoặc dùng uvicorn (Python):
pip install uvicorn
```

### "❌ CORS Error"

**Lỗi:**
```
Access to XMLHttpRequest has been blocked by CORS policy
```

**Nguyên nhân:** Khác domain/port

**Solution:**

1. **Nếu dùng Node.js:**
```javascript
res.setHeader('Access-Control-Allow-Origin', '*');
```

2. **Nếu dùng Python:**
```bash
pip install flask-cors
from flask_cors import CORS
CORS(app)
```

3. **Nếu dùng Nginx:**
```nginx
add_header Access-Control-Allow-Origin "*";
add_header Access-Control-Allow-Methods "GET, HEAD, OPTIONS";
```

---

## 🚀 **Production Deployment**

### AWS S3 + CloudFront
```bash
# Upload video
aws s3 cp movie.mp4 s3://my-bucket/videos/

# URL
https://d12345.cloudfront.net/videos/movie.mp4
```

### Digital Ocean Spaces
```
https://my-space.nyc3.digitaloceanspaces.com/videos/movie.mp4
```

### Bunny CDN (Giá rẻ)
```
https://cdn.bunnycdn.com/zone/videos/movie.mp4
```

### Mux (Streaming chuyên nghiệp)
```
https://stream.mux.com/...
```

---

## 📚 **Tài liệu Thêm**

- MDN HTML5 Video: https://developer.mozilla.org/en-US/docs/Web/HTML/Element/video
- FFmpeg Guide: https://ffmpeg.org/documentation.html
- HLS Spec: https://datatracker.ietf.org/doc/html/draft-pantos-http-live-streaming

---

**Bạn đã sẵn sàng phát video phim! 🎬🍿**
