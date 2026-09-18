# Antigravity Skills for WindowsWeather

This file documents the specialized skills available for the **WindowsWeather** project when working with the **Antigravity CLI** (`agy`).

---

## 1. Available Workspace Skills

Skill Name | Location | Description & When to Use
:--- | :--- | :---
[`windows-weather`](file:///.agents/skills/windows-weather/SKILL.md) | [`.agents/skills/windows-weather/SKILL.md`](file:///.agents/skills/windows-weather/SKILL.md) | **Primary Skill**. Specialized runbook for building, testing, packaging as MSIX, sideloading, diagnosing runtime crashes, and implementing Fluent/WinUI 3 features.

---

## 2. Antigravity Skill Discovery & Loading

Antigravity CLI automatically discovers custom skills by scanning the `.agents/skills/` directory at the project root.

### Structure
```
F:\Weather\
├── GEMINI.md                           # Contextual workspace rules (always-on)
├── SKILLS.md                           # Skills reference & index
└── .agents\
    └── skills\
        └── windows-weather\
            └── SKILL.md                # Specialized WindowsWeather skill definition
```

- **Progressive Disclosure**: Antigravity loads the skill's name and description into context. When a relevant request is made (such as *"package as MSIX"*, *"diagnose crash"*, or *"fix XAML margin"*), the agent progressively reads the full runbook.
- **Precedence**: Workspace skills defined in `.agents/skills/` take highest priority over global and built-in skills.

---

## 3. Key Runbooks in `windows-weather`

### A. MSIX Sideload Packaging & Launch
To package, sign with local test certificate, install, and execute the application:
```powershell
powershell -ExecutionPolicy Bypass -File .\build-and-run-msix.ps1
```
*Note*: This automatically bypasses IL trimming to prevent WinRT CCW vtable stripping crashes.

### B. Fast Unpackaged Development
To iterate quickly without packaging overhead:
```powershell
dotnet run -c Debug
```

### C. Crash & Exception Diagnosis
Check diagnostic log files:
- Startup checkpoints: `startup.log`
- Unhandled XAML exceptions: `app_error.log`
- Windows Application Event Log:
  ```powershell
  Get-WinEvent -FilterHashtable @{LogName='Application'; Level=1,2; StartTime=(Get-Date).AddMinutes(-30)}
  ```

---

## 4. Complementary Built-in & Global Skills

When pair programming in this repo, the following global skills can also be leveraged with Antigravity:
- **`winui3-orchestrator`**: Multi-agent orchestration for WinUI 3 architecture, dependency verification, and automated tests.
- **`ponytail`**: Promotes minimal, clean implementations and reduces over-engineering.
- **`agy-customizations`**: Reference guide for configuring rules, skills, plugins, and MCP servers in Antigravity.
