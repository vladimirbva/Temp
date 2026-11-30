# ЗАДАЧА П1 — Doctor + полный список атомов (read-only)

Статус: АКТИВНА (30.11.2026). Режим прогона: «бегом» (см. 01_DECISIONS.md раздел 8):
смоуки отложены до конца, приёмка ассистентом — по коду порции.
Приоритет источников: `01_DECISIONS.md` > `conductor_wpf_blueprint.md`.
База: порция П0 принята (03_P0_REVIEW.md) — использовать её каноническую вторую выдачу.

## ЦЕЛЬ П1

Две вкладки в окне: «Атомы» (полный список 439 с фильтрами и цветами состояний + деталь
выбранного атома) и «Doctor» (проверки окружения). Всё только для чтения; ничего в
state.json/journal.jsonl не пишется.

## ФАЙЛЫ (точный список)

```
ConductorWpf/MainWindow.xaml                 — изменить: TabControl (Атомы, Doctor), статус-строка внизу остаётся
ConductorWpf/MainWindow.xaml.cs              — если нужны изменения
ConductorWpf/ViewModels/ShellViewModel.cs    — обновить, статус общий
ConductorWpf/ViewModels/AtomListViewModel.cs — новый
ConductorWpf/ViewModels/AtomDetailViewModel.cs — новый
ConductorWpf/ViewModels/DoctorViewModel.cs   — новый
ConductorWpf/Views/AtomsPage.xaml            — новый
ConductorWpf/Views/AtomsPage.xaml.cs         — новый
ConductorWpf/Views/AtomDetailPage.xaml       — новый
ConductorWpf/Views/AtomDetailPage.xaml.cs    — новый
ConductorWpf/Views/DoctorPage.xaml           — новый
ConductorWpf/Views/DoctorPage.xaml.cs        — новый
ConductorWpf/Core/DoctorService.cs           — новый
ConductorWpf/Core/StateColors.cs             — новый
```

## ТРЕБОВАНИЯ

**StateColors.cs** — цвет строки по состоянию (машина состояний фиксированная):
Ready #E8E8E8 · PromptIssued #FFF3C4 · Parsed #DDEBFF · Placed #E2F5DC ·
Verified #C8E8C0 · Accepted #D8F0D0 + жирный · Failed #F8D0D0 ·
состояния в state.json нет → Ready.

**AtomListViewModel**:
- ObservableCollection строк: Id, Step, Round (из id «0.1-A1» → раунд «0.1»), Title, State;
- фильтры: текст (contains по id/title), раунд (все/R0…R16 — из фактических значений),
  состояние (все/Ready/PromptIssued/Parsed/Placed/Verified/Accepted/Failed);
- порядок — как в plan.json; счетчик «показано N из 439»;
- состояние берётся из StateStore.Load(); attempts — в деталь.

**AtomDetailViewModel** (выбор атома в списке; read-only):
- task целиком, decisions (текст решений из registry), deps (id + текущие состояния),
- таблица checks: id, kind, файл/cmd/expect/q/count,
- allow/protect списками; attempts, текущее состояние.

**DoctorService** — проверки (мета из plan.meta: productRepo, pgBin):
1. productRepo существует; в нём есть pnpm-workspace.yaml или turbo.json; есть .git;
2. git доступен: Process.Start("git", "--version"), захват вывода, таймаут 10 с;
3. psql: pgBin\psql.exe существует;
4. ROOT: plan.json, state.json (если нет — предупредить, не ошибка), journal.jsonl (если нет — предупредить);
5. ROOT\in, ROOT\out — существуют (создавать не надо);
6. Ручные пункты: если в meta есть manualChecks — перечислить; иначе «нет ручных пунктов».
Формат вывода: список строк с пометками [OK]/[WARN]/[FAIL], без диалогов; никаких
исключений наружу (сбой проверки → строка [WARN] с причиной).

**DoctorViewModel** — кнопка «Doctor», busy-гейт (повторный запуск запрещён), список результатов,
время выполнения в статус-строке.

## ОГРАНИЧЕНИЯ

- PlanService/StateStore/Log НЕ менять (кроме ShellViewModel).
- DoctorService может запускать только git --version; никаких других внешних процессов.
- Ничего не писать в state.json/journal.jsonl/in/out.
- NuGet: без новых пакетов; все элементы — из WPF + CommunityToolkit.Mvvm.

## ФОРМАТ ВЫДАЧИ

Каждый файл — отдельный блок кода с путём в комментарии первой строки; в конце —
пронумерованный список команд владельца в порядке выполнения.

## КОНЕЧНЫЕ ПРОВЕРКИ (в единый смоук в конце прогона)

- 439 атомов в списке; фильтры по раунду/состоянию/тексту работают;
- выбор атома открывает деталь (task, решения, deps с состояниями, проверки);
- Doctor показывает реальное окружение владельца: репо, git, psql, in/out;
- смена вкладок без ошибок, лог пишется.
