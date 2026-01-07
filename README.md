# GrayRaven - 戰雙帕彌什資料查詢器

這是一個使用 .NET MAUI 開發的跨平台應用程式，旨在為遊戲《戰雙帕彌什 (Punishing: Gray Raven)》的玩家提供一個快速、準確、易於使用的角色與武器資料庫。

## ✨ 主要功能

- **角色列表**: 清晰展示遊戲中所有可用的角色，包含其名稱、階級與稱號。
- **角色詳情**: 提供每個角色的詳細資料，包括屬性、武器、背景故事與生理數據。
- **搜尋與篩選**: 允許使用者透過關鍵字搜尋，或根據階級 (Rank)、類型 (Class) 和武器類型 (Weapon) 進行篩選。
- **跨平台支援**: 一致的體驗，在 Windows、Android 和 iOS 上都能順暢運行。

## 🎯 目標平台

本應用程式設計為可在以下平台原生運行：
- Windows 10/11
- Android 8.0 (Oreo) 及更高版本
- iOS 14.0 及更高版本

## 🛠️ 技術堆疊

- **框架**: .NET MAUI (C#)
- **架構**: MVVM (Model-View-ViewModel)
- **開發環境**: Visual Studio 2022

## 🔌 資料來源

本應用程式的所有資料均來自以下 API：
- **API URL**: `https://pgr-api.vercel.app/api/`

感謝 API 提供者維護並分享這些寶貴的遊戲資料。

## 🚀 如何建置與執行

1.  **前置需求**:
    - 確認已安裝 [.NET MAUI 開發環境](https://learn.microsoft.com/zh-tw/dotnet/maui/get-started/installation)。
    - 建議使用 Visual Studio 2022。

2.  **複製專案**:
    ```bash
    git clone <repository-url>
    cd GrayRaven
    ```

3.  **開啟與建置**:
    - 使用 Visual Studio 2022 開啟 `GrayRaven.sln` 方案。
    - Visual Studio 會自動還原 NuGet 套件。
    - 在工具列選擇您要執行的目標平台（例如：Windows Machine、Android 模擬器或實體裝置）。
    - 按下 `F5` 或點擊「執行」按鈕來建置並啟動應用程式。

## 🔮 未來展望

- **多語言支援**: 增加介面語言切換功能。
- **圖片顯示**: 當 API 支援時，顯示角色與武器的圖片。
- **隊伍模擬器**: 讓使用者可以自由搭配隊伍組合。
- **資料排序**: 提供更豐富的列表排序選項。
- **我的最愛**: 允許使用者收藏常用角色。
