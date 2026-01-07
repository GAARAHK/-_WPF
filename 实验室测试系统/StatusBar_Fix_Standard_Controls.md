# ?? 状态栏修复确认 (使用标准控件)

## ? 修复方案

### 1. 替换 `ui:InfoBar` 为 `Border`
`ui:InfoBar` 通常用于显示特定的消息或警报，其内部模板可能不适合作为通用的状态栏容器（可能导致内容被隐藏或布局异常）。我们将其替换为标准的 WPF `Border` 控件。

```xaml
<Border Grid.Row="3" 
        Margin="12,0,12,12" 
        Padding="12,8"
        Background="{DynamicResource SubtleFillColorSecondaryBrush}"
        BorderBrush="{DynamicResource ControlStrokeColorDefaultBrush}"
        BorderThickness="1"
        CornerRadius="8">
    <Grid>
        <!-- 状态信息和时间 -->
    </Grid>
</Border>
```

### 2. 样式调整
- **背景与边框**：使用了与上方卡片一致的 `SubtleFillColorSecondaryBrush` 和 `ControlStrokeColorDefaultBrush`，保持整体风格统一。
- **图标颜色**：为信息图标添加了 `SystemAccentColorLight1Brush`（浅蓝色），以模拟原 `InfoBar` 的 "Informational" 语义颜色。
- **布局优化**：调整了 Margin 和 Padding，使其与界面其他部分更加协调。

## ?? 预期效果
- **内容可见**：状态文本和时间现在应该能正常显示，不再受 `InfoBar` 内部逻辑的影响。
- **布局正常**：左侧显示状态信息，右侧显示时间，且垂直居中。
- **视觉一致**：状态栏现在看起来像是界面底部的一个固定面板，而不是一个悬浮的通知条。

请运行程序验证状态栏是否正常显示信息。
