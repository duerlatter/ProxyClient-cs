# ProxyClient-cs

`ProxyClient-cs` 是一个基于 C# 开发的内网穿透客户端，用于将本地网络服务通过 Socks5 代理服务端映射至公网，实现外网访问内网服务的能力。

项目配套服务端地址 👉 [duerlatter/socks5-proxy](https://github.com/duerlatter/socks5-proxy)

---

## ✨ 功能特性

- 🌐 支持 TCP 转发，内网服务暴露至公网
- ⚙️ 自动生成配置文件 `config.ini`
- 🔐 支持简单配置与运行，快速上手
- 📁 支持多服务并发穿透（视服务端支持而定）

---

## 🚀 快速开始

### 1️⃣ 下载客户端程序并启动

启动程序后，当前目录下会生成一个配置文件：

```ini
[server]
ServerHost=your.server.com  ; 服务端地址
ServerPort=9000             ; 服务端端口
````

### 2️⃣ 编辑 config.ini

将 `ServerHost` 和 `ServerPort` 替换为实际服务端地址和端口。

### 3️⃣ 启动内网穿透连接

双击运行程序或命令行启动：

```bash
ProxyClient-cs.exe
```

客户端将自动连接服务端并开启代理通道。

---

## 📦 配套服务端

请使用以下服务端项目进行配合部署：

🔗 [https://github.com/duerlatter/socks5-proxy](https://github.com/duerlatter/socks5-proxy)

部署后请确保服务端端口可公网访问，并支持 Socks5 通信。

---

## 🧩 常见问题

* **Q:** 程序启动没有连接上怎么办？
  **A:** 请检查 `ServerHost` 是否填写正确、服务端是否已启动并开放端口。

* **Q:** 能否支持多个穿透目标？
  **A:** 当前版本视服务端实现而定，计划支持多端口或多路复用配置。

---

## 📄 License

本项目基于 MIT 协议开源，欢迎自由使用和二次开发。

---

## 🙋‍♂️ 贡献 & 联系

欢迎提交 Issues、PR 或建议！


