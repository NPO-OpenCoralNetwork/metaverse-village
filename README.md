# Metaverse Village Project

## 📖 Overview
**"リアルの村と接続する、新しいメタバース"**

このプロジェクトは、物理的な「リアルの村」とデジタルな「メタバース」をシームレスに接続するデスクトップアプリケーション開発プロジェクトです。
単なる3D空間の共有にとどまらず、日々のタスク管理、経済活動、そしてAIエージェントとの共生を通じて、デジタルと物理世界の境界を溶かすことを目指しています。

現在、まずはリアルの小さな村においてこのメタバースエコシステムを再現・実装する実証実験（Pilot）を試みています。

## ✨ Key Features (Vision)

- **🌏 Real & Virtual Connection**: リアルの村の活動がメタバースに反映され、メタバースのアクションがリアルに還元されます。
- **✅ Task Management & Nexloom Integration**: 
  - プロジェクト管理ツール「Nexloom」と連携し、タスクの進捗を視覚化。
  - ゲーム感覚で現実のタスクを消化できるシステム。
- **🛒 Economy & Shop**: 
  - 独自通貨を導入。
  - ゲーム内アイテムだけでなく、**リアルの物品（野菜や特産品など）**も独自通貨で購入可能にするショップ連携。
- **🤖 Personal AI Agents**: 
  - ユーザー一人ひとりにパーソナルAIが存在。
  - ユーザーが不在の時もAIがメタバース内で活動し、ログを残したり、インタラクションを行います。

## 🏗 Architecture

**Desktop Application (Unity) + Web API**

- **Client**: Unity (URP) を使用した高品質な3Dデスクトップアプリケーション。
- **Backend**: Web APIを通じてデータの同期、トランザクション処理、AIロジックの統合を行います。

## 📂 Project Structure

現在のUnityプロジェクトの主要な構成は以下の通りです。

```text
/
├── Assets/           # プロジェクトのコアデータ
│   ├── Scenes/       # ゲームシーン（村のマップなど）
│   ├── Scripts/      # C# スクリプト（ロジック、API通信）
│   ├── Prefabs/      # 再利用可能なオブジェクト
│   ├── Materials/    # マテリアル・テクスチャ
│   └── ...
├── Packages/         # Unity Package Managerの依存関係定義
├── ProjectSettings/  # Unityのプロジェクト設定（Input, Physics, Graphics等）
└── .gitignore        # Git管理除外設定（非常に重要）
```

※ `Library`, `Logs`, `UserSettings` フォルダはGitリポジトリには含まれませんが、Unityエディタでプロジェクトを開くと自動的にローカルで生成されます。

## 🤝 Collaboration & Git Guidelines

UnityプロジェクトをGitで共同開発するためには、以下のルールを厳守してください。

### 1. 初回セットアップ (Clone)
リポジトリをクローンした後、Unity Hubから対象フォルダを開いてください。
```bash
git clone https://github.com/NPO-OpenCoralNetwork/metaverse-village.git
```
※ 初回起動時、Unityは `Library` フォルダを再構築するため、時間がかかる場合があります。

### 2. コミット・プッシュ時の注意
このプロジェクトには `.gitignore` が適切に設定されています。
**以下の自動生成フォルダは絶対にコミットしないでください。** これらを共有するとコンフリクトの原因になり、リポジトリサイズが肥大化します。

- ❌ `Library/`
- ❌ `Temp/`
- ❌ `Logs/`
- ❌ `UserSettings/`

### 3. 大きなファイルについて
100MBを超えるアセット（高解像度テクスチャやモデルデータ）を追加する場合は、Git Large File Storage (LFS) の導入を検討する必要があります。現在は基本的なアセットのみで構成されています。

## 💬 Communication & Project Management

本プロジェクトでは、円滑なコラボレーションのために **Nexloom** を全面的に活用します。

- **💬 Text Chat**: 日常的な相談、技術的な議論、報告・連絡などはすべて Nexloom のチャット機能で行います。
- **📄 Documentation**: 仕様書、議事録、各種ガイドラインなどのドキュメント管理も Nexloom 上で一元管理されます。
- **✅ Task Management**: 開発タスク、バグ報告、マイルストーンの管理は Nexloom のタスク管理機能を使用して進捗を共有します。

何か不明点や議論が必要な場合は、まず Nexloom の適切なチャンネルで発信してください。

## 📝 Documentation
詳細な仕様書、APIドキュメント、セットアップガイドは順次 Nexloom および本リポジトリに実装・追記予定です。
