# Zming.Crypto 项目技术介绍

## 项目概述

Zming.Crypto 是一个基于 WPF 的加密工具应用程序，提供 AES 和 DES 加密解密功能。

## 技术栈

| 分类 | 技术 | 版本 |
| :--- | :--- | :--- |
| 框架 | .NET | 10.0 |
| UI 框架 | WPF | - |
| MVVM 工具包 | CommunityToolkit.Mvvm | - |
| JSON 序列化 | Newtonsoft.Json | 13.0.3 |

## 项目结构

```
Zming.Crypto/
├── Converter/           # 数据转换器
│   └── DateTimeConverter.cs
├── Encryption/          # 加密算法模块
│   ├── CAES.cs          # AES 加密解密
│   └── CMD5.cs          # DES 加密解密
├── ViewModel/           # 视图模型
│   ├── MainWindowViewModel.cs
│   └── ViewModelLocator.cs
├── App.xaml             # 应用入口
├── MainWindow.xaml      # 主窗口
└── Zming.Crypto.csproj  # 项目配置
```

## 核心功能

### 1. AES 加密解密

**位置**: `Encryption/CAES.cs`

- **算法**: AES-128 (CBC 模式, PKCS7 填充)
- **密钥长度**: 16 字节 (128 位)
- **方法**:
  - `EncryptByAES(string input)` - AES 加密
  - `DecryptByAES(string input)` - AES 解密

### 2. DES 加密解密

**位置**: `Encryption/CMD5.cs`

- **算法**: DES (对称加密)
- **方法**:
  - `MD5Encrypt(string pToEncrypt, string sKey)` - DES 加密
  - `MD5Decrypt(string pToDecrypt, string sKey)` - DES 解密
  - `Encode(string data, string Key_64, string Iv_64)` - 通用加密
  - `Decode(string data, string Key_64, string Iv_64)` - 通用解密

### 3. MVVM 架构

**位置**: `ViewModel/MainWindowViewModel.cs`

使用 CommunityToolkit.Mvvm 实现：
- `ObservableObject` - 数据绑定基类
- `[ObservableProperty]` - 属性通知
- `[RelayCommand]` - 命令绑定
- 异步任务处理加密解密操作

## 设计模式

- **MVVM**: 分离视图与业务逻辑
- **静态工具类**: 加密算法封装为静态方法
- **异步编程**: 使用 `async/await` 避免 UI 阻塞

## 依赖包

- `CommunityToolkit.Mvvm` - MVVM 框架
- `Newtonsoft.Json` - JSON 序列化

## 运行环境

- .NET 10.0 或更高版本
- Windows 操作系统
- Visual Studio 2022 或更高版本
