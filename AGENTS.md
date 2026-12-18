# AGENTS.md

本文件面向在本仓库工作的 AI agent. 开始改动前先读本文件, 并遵守其中的要求.

## 工作区说明

ClassSchedule 是基于 Avalonia UI 12 和 .NET 11 (C# 15) 的跨平台课程表应用, 同时支持桌面端 (Windows / Linux / macOS) 与 Android. 采用分层架构与 MVVM (CommunityToolkit.Mvvm), 使用 EF Core + SQLite 持久化. 项目处于早期开发阶段, 已具备课表列表、新建课表、导航栈、浮层、全局提示、主题设置、文件日志与单元测试等工程基础.

目录结构:

- `srcs/ClassSchedule.Domain/` — 领域层, 零依赖 (无 ProjectReference / PackageReference). 课程表聚合 `Timetable` (按节次、课程、片段拆为 partial 文件), 实体 `Course` / `Fragment` / `PeriodDefinition`, 模型 `OrdinalRange` / `Result` / `ErrorCode` / `Weekday` / `SemesterDay` 与日期、枚举扩展方法.
- `srcs/ClassSchedule.Infrastructure/` — 基础设施层. EF Core SQLite 持久化 (`AppDbContext`, `Configurations/`, `Migrations/`, `TimetableRepository`, `DatabaseInitializer`), 文件日志 (`FileLoggerProvider`, `FileLoggerOptions`), `FileSystem`, `UnhandledExceptionHelper` 和 `AddInfrastructure()` DI 注册; 引用 Domain.
- `srcs/ClassSchedule.UI.Shared/` — UI 共享层. 组合根 `App` (`CreateServices<T>()`), 视图模型 (`ShellViewModel`, `NavigationStack`, `OverlayHostViewModel`, 页面与浮层视图模型), 视图 (`Views/`, `ShellView` 等), UI 模型与转换器, `AddUIShared()` DI 注册; 引用 Infrastructure.
- `srcs/ClassSchedule.UI.Desktop/` — 桌面端入口 (`Program.cs`, `ShellWindow`, `ShellInitializer`), 发布 linux-x64 / osx-x64 / win-x64.
- `srcs/ClassSchedule.UI.Android/` — Android 端入口 (`MainActivity`, `MainApplication`, `ShellInitializer`), 目标框架 `net11.0-android`, 最低支持 API 30.
- `tests/` — 三个测试项目 `ClassSchedule.Domain.Tests`, `ClassSchedule.Infrastructure.Tests`, `ClassSchedule.UI.Shared.Tests`, 使用 xUnit v3 + Moq 和 Microsoft.Testing.Platform; UI 测试使用 Avalonia.Headless.
- `.github/` — CI, CodeQL, dependency review, dependency submission, release 发布与删除等 workflow, Dependabot 配置和 Issue / PR 模板.
- `.agents/skills/` — 仓库级技能, 版本锁定在 `skills-lock.json` (来源 dotnet/skills, MIT).

根目录的构建配置: `ClassSchedule.slnx` 是解决方案; `Directory.Build.props` 统一构建属性 (net11.0, Nullable, TreatWarningsAsErrors 等) 和版本; `Directory.Packages.props` 集中管理 NuGet 版本 (CPM); `.editorconfig` 是代码风格规则; `global.json` 固定 SDK 版本和测试运行器. README.md 为项目主文档.

## 常用命令

在仓库根目录运行:

```bash
dotnet build
dotnet test --solution ClassSchedule.slnx
dotnet run --project srcs/ClassSchedule.UI.Desktop
```

Android 目标需要已安装 .NET Android 工作负载 (`dotnet workload install android`). CI 会先还原, 再用 `dotnet build --no-restore --configuration Release -p:PublishReadyToRun=false` 构建整个解决方案, 并逐个测试项目执行 `dotnet test --project <测试项目> --configuration Release --no-build`.

## 开发约定

- **代码风格以 `.editorconfig` 为准**: 根目录 `.editorconfig` 是该仓库代码风格的唯一权威, 其中的规则非常多 (缩进, 命名, 修饰符, 表达式风格, 括号, 空白, 分析器严重级别等), 必须逐条遵守.
- `.editorconfig` 中的每一条规则都是强制的, 即使它的严重级别写的是 `suggestion`; 不要因为规则没有让构建报错就忽略. 不要只依据本文件或现有代码的例子推断风格, 与 `.editorconfig` 不一致时以 `.editorconfig` 为准.
- 同时遵守 `Directory.Build.props` 中的现有设置; `TreatWarningsAsErrors` 已开启, 构建不允许出现警告, 不要削弱分析器或警告设置.
- 包版本统一写在 `Directory.Packages.props` (CPM), 不在 `.csproj` 里写 `Version`.
- 保持分层依赖方向: `Domain` <- `Infrastructure` <- `UI.Shared` <- `UI.Desktop` / `UI.Android`. `Domain` 保持零依赖, 不引用 EF Core、DI 等包.
- 修改行为时同步新增或更新对应测试, 确保 `dotnet build` 和 `dotnet test` 通过.
- 新增或修改 EF Core 模型时同步生成迁移, 迁移文件位于 `srcs/ClassSchedule.Infrastructure/Migrations/`.
- 提交信息使用 Conventional Commits.

## CHANGELOG 约定

- 重要变更记录到 `CHANGELOG.md` 的 `[Unreleased]` 部分, 按 Keep a Changelog 的 `Added` / `Changed` / `Removed` / `Fixed` 分类.
- **每行简短, 不能太长**: 每条变更占一行, 以 `- ` 开头, 用一句话说明一件事; 不要折行或写成长段落, 写不下就拆成多条.
- 使用中文描述, 保留必要的专有名词与代码标识符; 一句话说不完的变更拆成多条.

## XML 文档注释 (强制)

适用于仓库内所有手写 C# 源码 (测试项目也包含在内; 自动生成的迁移文件等生成代码除外). 新增或修改代码时, 同时补齐或更新对应的 XML 文档注释.

1. **全覆盖**: 每个类型 (class / struct / record / interface / enum / delegate, 含嵌套类型) 和每个成员 (字段, 常量, 属性, 索引器, 构造函数, 方法, 事件, 枚举成员等), 不论访问级别和成员类型, 都必须有 IDE 可识别的 XML 文档注释 (声明前的 `///` 注释).
2. **语言**: 注释正文用中文; 标点用英文半角 (`,`, `.`, `:`, `;`, `()` 等), 不用全角标点.
3. **简短**: 用 `<summary>` 简短说明; 默认不写 `<remarks>`, 除非确有必要.
4. **按签名补标签**:
   - 有参数: 每个参数写 `<param name="参数名">说明</param>`.
   - 有返回值: 返回类型不是 `void` 且不是非泛型 `Task` / `ValueTask` 时写 `<returns>说明</returns>`; `Task<T>` / `ValueTask<T>` 等有结果的异步返回类型要写, 纯 `Task` 或 `ValueTask` 不写.
   - 会抛出异常: 写 `<exception cref="异常类型">说明</exception>`.
   - 有泛型参数: 写 `<typeparam name="T">说明</typeparam>`.
5. **引用写法**: 引用类型或成员用 `<see cref="类型或成员"/>`, 引用关键字用 `<see langword="null"/>` / `<see langword="true"/>` 等, 引用参数用 `<paramref name="参数名"/>`, 引用泛型参数用 `<typeparamref name="T"/>`; 不要只写纯文本.
6. **继承文档**: 实现接口成员或重写基类成员时优先用 `<inheritdoc/>`; 没有可继承的文档时按上述要求写完整.
7. **方法体内少注释**: 让代码自解释, 默认不写行内注释; 只在解释不明显的意图或原因时写必要的注释, 不复述代码.

示例:

```csharp
/// <summary>
/// 判断指定序数是否在本区间内 (含两端).
/// </summary>
/// <param name="value">要判断的序数.</param>
/// <returns>如果在本区间内则为 <see langword="true"/>, 否则为 <see langword="false"/>.</returns>
public bool Contains(int value)
```
