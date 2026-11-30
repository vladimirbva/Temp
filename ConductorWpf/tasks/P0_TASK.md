# ЗАДАЧА П0 — каркас WPF-кондуктора (ConductorWpf, .NET 8, MVVM)

Статус: АКТИВНА (опубликована 30.11.2026, правка 20:18). Исполнитель: СС. Выдача: код текстом в чат.
Приоритет источников: `01_DECISIONS.md` > `conductor_wpf_blueprint.md`. Вводная: `00_BRIEFING_CC.md`, `README.md`.

## РЕШЕНИЯ ВЛАДЕЛЬЦА, ВСТУПИВШИЕ В СИЛУ (30.11.2026, раздел 7 01_DECISIONS.md)

- NuGet-пакеты — **РАЗРЕШЕНЫ БЕЗ ОГРАНИЧЕНИЙ** (решение владельца 20:18). Рекомендуемый
  минимум для П0: CommunityToolkit.Mvvm. Умеренность приветствуется: пакет — только если
  решает задачу порции; обоснование — в отчёте по порции.
- WinForms-оболочка ConductorUI — **удаляется немедленно** (шаг владельца, см. ниже). WPF пишется «как заново», с опорой на опыт.
- Консольный `conductor` — остаётся в репо как неактивный справочный код; в рабочий цикл не входит, не трогаем.

## ЦЕЛЬ П0

Первый компилируемый каркас WPF-приложения, которое станет кондуктором. Из этой порции
должно получиться: приложение запускается, видит план, показывает сводку и список атомов,
не падает при отсутствии/битом плане, пишет лог. Больше ничего.

## ФАЙЛЫ (точный список; ничего сверх)

```
ConductorWpf/ConductorWpf.csproj
ConductorWpf/App.xaml
ConductorWpf/App.xaml.cs
ConductorWpf/MainWindow.xaml
ConductorWpf/MainWindow.xaml.cs
ConductorWpf/Core/Root.cs
ConductorWpf/Core/Log.cs
ConductorWpf/Core/PlanService.cs
ConductorWpf/Core/StateStore.cs
ConductorWpf/Models/Atom.cs
ConductorWpf/Models/Check.cs
ConductorWpf/ViewModels/ShellViewModel.cs
```

Размещение: папка `C:\s\conductor\ConductorWpf\`.

## ТРЕБОВАНИЯ ПО КОМПОНЕТАМ

**Root.cs** — константа `ROOT = @"C:\s\conductor"` (позже переедет в конфиг; сейчас так).

**Log.cs** — перенос 1:1 из консольного Program.cs: файл лога рядом с exe (`log\YYYYMMDD.log`),
сессии, префиксы времени; семантику не менять. Уровни: Info/Warn/Error.

**App.xaml(.cs)** — обработчик `DispatcherUnhandledException`: Log.Error + MessageBox с
причиной, `e.Handled = true`. Приложение не должно «молча» закрываться.

**PlanService.cs**:
- чтение `ROOT\plan.json` в typed-модели (`Atom`, `Check` — `record`/`class` с
  `[JsonPropertyName]`; чтение — System.Text.Json);
- самопроверка (по Program.cs v6.1, 1:1):
  1) atoms непуст; все ссылки `decisions` → registry; все `deps` → atoms;
  2) все проверки валидны по kind (7 kinds: ManualConfirm требует q; GrepCount — count;
     OutputMatch/OutputAbsent — cmd+expect; GrepPresent/GrepAbsent/GrepCount — file);
  3) expect-регулярки компилируются;
  4) наличие top-level `pins`, `noHallucination`, `outputContract` — при отсутствии:
     **PLAN_INVALID с именем недостающего поля** (НЕ NRE);
- результат: `PlanResult { Plan, Errors[] }`; ошибки — текстовые, с id атома.

**StateStore.cs** — только чтение: `ROOT\state.json` через `JsonNode`; null-safe, если
файла нет (новая установка). Отдаёт: словарь `id → {state, attempts}`, `current`. Ничего
не пишет (запись — в последующих порциях).

**ShellViewModel.cs** (CommunityToolkit.Mvvm):
- `ObservableCollection<AtomRow>`: id, title, state («—» в П0);
- сводка: `plan v2.3-final · атомов: 439 · current: — · PLAN OK / PLAN INVALID: <ошибки N>`;
- атрибут `planVersion` читать из `meta.planVersion`, не хардкодить.

**MainWindow.xaml** — окно «Conductor — САЛОН.ОС»: DataGrid атомов (только чтение),
нижняя статус-строка, пустая зона под будущие кнопки. Скучно и минимально.

## ОГРАНИЧЕНИЯ

- Не запускать консольную логику, не использовать `Process.Start` для логики кондуктора.
- Ничего не писать в `state.json` / `journal.jsonl`.
- Не создавать файлы сверх списка.
- NuGet: любые пакеты разрешены; в П0 достаточно CommunityToolkit.Mvvm.
- C# 12 / .NET 8; `net8.0-windows`, `<UseWPF>true</UseWPF>`.
- Если что-то в задаче непонятно или противоречит blueprint — вопрос в чат, не додумывать.

## ФОРМАТ ВЫДАЧИ (контракт вывода этой задачи)

Каждый файл — отдельный блок кода, путь файла — комментарий в первой строке блока.
В конце — пронумерованный список команд для владельца, в порядке выполнения.

## ШАГ ВЛАДЕЛЬЦА ПОСЛЕ ВЫДАЧИ (порядок команд СС повторяет этот список)

1. Компиляция: `dotnet build ConductorWpf/ConductorWpf.csproj` (или в Visual Studio).
2. Удаление WinForms-оболочки: в Visual Studio удалить проект `ConductorUI` из решения
   (правой кнопкой → Remove), затем физически удалить папку. Консольный `conductor` НЕ трогать.
3. Запуск приложения: окно открывается, DataGrid показывает 439 атомов, статус `PLAN OK`.
4. Контроль PLAN_INVALID: переименовать `plan.json` → приложение показывает `PLAN_INVALID`,
   не падает; вернуть файл на место.
5. Лог: в `bin\...\log\` появился файл лога.
6. Отчёт владельца в чат Алисе: результат смоука; при расхождениях — текст ошибок.

## СМОУК-КРИТЕРИИ П0 (приёмка)

- Сборка ок (0 ошибок).
- Окно открывается; 439 атомов в списке; `PLAN OK` в статус-строке.
- Отсутствие plan.json → PLAN_INVALID (без падения).
- Лог-файл создаётся.
