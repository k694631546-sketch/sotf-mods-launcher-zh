# 汉化术语表（Sons of the Forest 模组 / 启动器）

统一译名，两个项目（Nebula Menu 模组、SotF Mods Launcher 启动器）必须一致。这是 SotF（森林之子）游戏环境。

## 核心术语
- mod / mods / Mod → 模组
- launcher → 启动器
- modpack → 整合包
- profile → 配置（存档配置 / 玩家配置）；"PROFILE" 单独出现译「配置」
- game settings → 游戏设置
- saved games / save → 存档；"Save now" → 立即存档
- host → 房主；guest → 访客；single player → 单人游戏；multiplayer → 多人游戏
- server → 服务器
- cheat / cheats → 作弊（作弊功能）
- hotkey / key → 热键 / 按键（"key" 单指按键时译「按键」）
- setting / settings → 设置

## 角色（SotF 官方中文译名，保持一致）
- Kelvin → 凯文
- Virginia → 维吉尼亚

## 界面用语
- Search → 搜索
- Close → 关闭
- Cancel → 取消
- Save → 保存（存档语境）/ 存档
- Load → 载入（与游戏官方菜单一致）
- Restore → 恢复
- Rename → 重命名
- Reset → 重置
- Delete → 删除
- Remove → 移除
- Back → 返回
- Settings → 设置
- Options → 选项
- Continue → 继续
- Exit → 退出
- Yes / No → 是 / 否
- On / Off → 开 / 关
- Enabled → 启用
- Amount → 数量
- Preset → 预设
- Custom → 自定义
- Default → 默认
- None → 无
- All → 全部
- New → 新建
- Speed → 速度
- Range → 范围
- Brightness → 亮度
- Colour / Color → 颜色
- Thickness → 粗细
- Solid → 实线
- See-through → 半透明
- Dotted → 虚线

## 玩法/功能（SotF 语境）
- Fly / Flying / FLY → 飞行
- Run → 奔跑
- Movement → 移动
- Teleport → 传送
- Inventory → 物品栏（游戏官方用词）；Backpack → 背包
- Items → 物品
- Building / Build → 建造
- Vehicles → 载具
- Golf cart → 高尔夫球车
- Knight V → 保留英文 Knight V（游戏官方用词）
- Crossbow → 十字弓弩
- Glider → 滑翔翼
- Look / appearance → 外观
- Performance → 性能
- ESP → 透视
- God mode → 上帝模式（游戏官方用词）
- Infinite health → 无限生命
- Infinite stamina → 无限体力
- Infinite ammo → 无限弹药
- No fall damage → 无坠落伤害
- No hunger / No thirst → 不饥饿 / 不口渴
- No cold → 不怕寒冷
- Always rested → 精力充沛
- Freeze time → 冻结时间
- Instant build → 秒建
- Logs / Planks / Stones → 原木 / 木板 / 石头
- Half log / Quarter log / Half plank → 半圆木 / 1/4圆木 / 半木板
- Log / Logs → 原木（"Logs: put away / take out" → 原木：收起 / 取出）
- Sticks → 木棍
- Lighter → 打火机
- Aim → 瞄准
- Weather → 天气
- Time of day → 时间（时刻）
- Sunny → 晴天；Cloudy → 多云；Light rain → 小雨；Medium rain → 中雨；Heavy rain → 大雨
- Autosave → 自动存档
- Backup → 备份
- FPS → 帧率 / FPS（保留 FPS 英文，描述用「帧率」）
- Grass → 草；Shadows → 阴影；Trees & objects distance → 树木与物体距离
- Pickup → 捡起；Zoom → 放大；Balanced → 平衡；Always → 总是（官方设置/提示用词）

> 官方词表来源：游戏 Addressables 中的 `localization-string-tables-chinese(simplified)(zh)` 与英文表
> （`Menus` / `Bindings` / `Items` / `SettingsTooltips` / `ScreenPrompts` 等）。物品名称以 `Items` 表为准。

## 键位/输入
- Ctrl / Shift / Alt → 保留 Ctrl / Shift / Alt（不翻译）
- Esc → Esc；Enter → 回车；Insert → Insert；Delete → Delete
- Left / Right → 左 / 右；Up / Down → 上 / 下
- Mouse 4 / Mouse 5 → 鼠标 4 / 鼠标 5；Middle mouse → 鼠标中键
- Keypad → 小键盘；Arrow → 方向键
- Fly key → 飞行键；Run speed → 奔跑速度；Boost key → 加速键

## 规则（重要）
1. 只翻译用户可见的 UI 文本（标题、按钮、标签、提示、说明、状态）。
2. **不要翻译**：配置文件里的键名/保存值（如 `Fly/Key`、`KelvinWorkSpeed`、`CartPreset`、`nm_global`）、文件路径、.cfg/.txt 文件名、日志/报错内部文本（如 `Menu draw error:`）、格式化模板（`{0}`、`{0:0}`）、正则、技术标识（`rias.sotf.nebulamenu`）。但**设置界面显示给用户的分组名、配置项名称和说明文字必须翻译**。
3. 保留富文本标签 `<b>` `<color=#...>` `</b>` `</color>` `<size=...>` 不变，只翻译标签之间的文字。
4. 保留占位符和数字格式，例如 `×{0:0.0}` → `×{0:0.0}`（不翻译），`Fly on (speed ` 这样的拼接片段要翻译成能衔接的文本。
5. 品牌名「Nebula Menu」「RedLoader」「SotF」「Sons of the Forest」保留原文或译为「森林之子」（游戏名）。
6. 输出为 JSON 对象：`{"英文原文": "中文译文"}`，键严格等于英文原串（含大小写、前后空格、标点）。
7. 译文用简体中文，语气简洁自然，贴合游戏 UI 风格。
8. 若某字符串是拼接片段（以空格或标点结尾/开头），译文也要保持可拼接（如 `Last saved ` → `上次存档：`，` min ago` → ` 分钟前`）。
