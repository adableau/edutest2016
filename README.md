# Campus Valley (Unity)

一个以校园为场景的像素风小型生活模拟。目标是用 Unity 搭建类似《星露谷物语》的核心系统：

- 校园教室场景
- 5 个 NPC 小朋友在教室中学习
- NPC 采用像素小人风格（美术占位即可）
- 时间流逝、日程与简单互动

## 使用方式

1. 在 Unity Hub 中新建 2D 项目（2021 LTS+ 推荐）。
2. 将本仓库中的 `Assets/` 目录复制到你的 Unity 项目根目录。
3. 创建一个教室场景（Tilemap 或普通 Sprite）。
4. 为 5 个 NPC 创建像素角色 Sprite，绑定 `NpcStudent` 脚本与 `NpcProfile` 资源。
5. 在场景里放置 `GameManager` 与 `GameClock`，即可运行。

## 设计目标

- 课堂内 NPC 有固定座位与日程
- 每位 NPC 有独立性格与简单对话
- 课堂时段：进入教室 -> 找座位 -> 学习 -> 课间活动 -> 回到座位
- 后续可扩展：操场、食堂、宿舍、社团等

## 文件概览

- `Assets/Scripts/Core`：时间、管理器
- `Assets/Scripts/NPC`：NPC 行为与日程
- `Assets/Scripts/Player`：玩家控制器
- `Assets/Scripts/Environment`：座位与交互物
- `Assets/Scripts/UI`：对话气泡
- `Assets/Scripts/Data`：NPC 档案 ScriptableObject
