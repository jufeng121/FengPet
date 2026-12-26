# FengPet · 豆芽

[YizFFeng](https://github.com/YizFFeng)　/　[桌面个性化](https://github.com/YizFFeng#桌面个性化) · [仅限非商业使用](LICENSE)

一只住在 Windows 桌面上的小黄鸭。走累了会打盹，摸摸头会冒爱心。

[下载 FengPet.exe](https://github.com/YizFFeng/FengPet/releases/latest) · [从源码构建](#从源码构建)

![豆芽散步、被摸头、吃饼干、被拎起和打盹](preview.png)

单击摸头，按住拖动，右键喂食或换装。

## 运行

Windows 10 / 11，64 位系统，使用系统自带的 .NET Framework 4.x。双击 FengPet.exe，豆芽从主屏幕右下方出发。程序没有安装步骤，不联网，不添加开机启动。可执行文件未做代码签名。

| 操作 | 效果 |
| --- | --- |
| 单击小鸭 | 摸摸头，或叫醒它 |
| 按住拖动再松开 | 换位置，松手后落到所在屏幕的工作区底边 |
| 右键小鸭或托盘图标 | 喂饼干、睡觉、换装、切换大小、退出 |
| 选择原地陪伴 | 停止散步，依然可以拖动和互动 |
| 双击托盘图标 | 隐藏或恢复，隐藏时暂停动画 |

90 秒没有和豆芽互动，它会睡着。只计算与宠物的互动时间，不记录键盘输入。菜单顶部显示累计吃过的饼干数。三套装扮是薄荷嫩芽、草莓贝雷帽和蓝莓毛线帽。

设置、位置和饼干数保存在 %LOCALAPPDATA%\FengPet\pet.ini。退出后删除该文件即可重置。再次运行时会回到保存位置对应的屏幕底部。若已在运行，重复启动不会创建第二只。

## 从源码构建

在此目录打开 PowerShell，执行以下命令。构建脚本使用 Windows 自带的 64 位 .NET Framework C# 编译器，无需下载 NuGet 包。先退出正在运行的程序。

~~~powershell
.\build.ps1
~~~

构建时会自动运行运动及透明画面测试。可额外运行窗口测试，返回值 0 表示通过。测试会短暂打开窗口，不读写宠物存档。失败时查看 smoke.log。

~~~powershell
(Start-Process .\FengPet.exe -ArgumentList '--smoke' -Wait -PassThru).ExitCode
~~~

Duck.cs 负责逐帧矢量绘制，Pet.cs 负责分层窗口、重力、定时器、托盘与设置。Tests.cs 覆盖四种更新频率、负坐标屏幕和 54 种画面组合。运行 FengPet.exe --samples 可重新生成预览及图标，随后重新构建即可更新内嵌图标。

## 设计参考

- [Deskmon Pet](https://github.com/BernaTameirao/deskmon-pet/tree/7bb3d14/src) 的拖动与落地行为。豆芽按秒计算重力和移动距离，长帧限制在 60 毫秒。
- [Deskpet](https://github.com/SpacervalLam/Deskpet) 的右键交互与尺寸控制。
- [DesktopPet-WPF](https://github.com/Darkraider888/DesktopPet-WPF) 的便携运行与本地设置。

本项目独立实现，没有引入上述项目的代码、模型或美术素材。当前版本没有接入邮箱和账本。

## 许可与第三方组件

**© 2026 [jufeng121](https://github.com/YizFFeng) · [Personal NC-SA 1.0](LICENSE) · 未经书面许可禁止商用**

原创部分可免费用于非商业用途，允许学习、修改和免费分享。分发改版须保留署名、标明修改、公开完整对应源码并沿用相同许可。商业授权可通过本仓库联系作者。

Non-commercial use only. Credit the author, identify changes and publish corresponding source under the same terms when sharing modifications.

Windows 和 .NET Framework 及系统字体按各自许可使用，本许可不授予字体文件的再分发权。
