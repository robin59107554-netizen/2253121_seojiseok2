# 2D Side Scroll Action Game Class Template

## 템플릿 버전 `261208`

> **이 숫자는 복사해 간 시점에 멈춰 있습니다.** 내 저장소의 `README.md`를 열어 확인하세요.
> **원본([hansung-game1/game-p](https://github.com/hansung-game1/game-p))의 숫자와 다르면** 그 뒤로 템플릿이 고쳐진 것입니다. **따라잡는 방법은 수업에서 안내합니다** - 먼저 지우거나 다시 받지 마세요.

### 바뀐 내용

| 버전 | 바뀐 것 | 내 프로젝트에 넣는 법 |
|---|---|---|
| `261208` | 배경(`bg1` ~ `bg4`)을 `Scene` 창에서 옮겨 구도를 맞춰도 Play를 누르면 다른 자리로 밀려 보이던 것 수정. Play 시작 때 배경 그림을 이어 붙이면서 땅(`Ground`) 길이의 가운데를 기준으로 다시 깔던 것을, **씬에 놓아 둔 배경 그림 자리**를 기준으로 이어 붙이도록 바꿈. Play 전에 보이는 배경이 Play 때도 그대로 나옴 (맨 뒤 하늘 `bg5`는 `261203` 대로 화면 가운데 고정) | **안 해도 됩니다** - Play 때 배경이 맞춰 둔 대로 보이면 그대로 두세요. 밀려 보이면 원본의 `Assets/_Project/01_Scripts/Environment/ParallaxLayer.cs` 파일 하나를 내 프로젝트의 같은 자리에 덮어쓰기 (`261203` 수정도 같이 들어감) |
| `261203` | 맨 뒤 하늘(`bg5`, `Parallax Factor` 1)이 `Game` 창 크기 · 화면 비율에 따라 Play 중 그림 반 장만큼 밀려 보이던 것 수정 (예: 오른쪽에 그린 달이 왼쪽에 나옴). `ParallaxLayer.cs` 가 하늘 그림 한 장의 가운데를 매 프레임 카메라 가운데에 맞춤. `bg1` ~ `bg4` 움직임은 그대로 | **안 해도 됩니다** - 하늘이 그린 대로 보이면 그대로 두세요. 밀려 보이면 원본의 `Assets/_Project/01_Scripts/Environment/ParallaxLayer.cs` 파일 하나를 내 프로젝트의 같은 자리에 덮어쓰기 |
| `261119` | `ActionTest` 씬에서 Play 중 화면의 모바일 점프 버튼을 누르면 Console에 빨간 `NullReferenceException` (`Jump()`)이 뜨던 것 수정. 점프 버튼의 `On Press` 칸에 남아 있던 예전 연결을 지움 (점프는 원래 정상, 빌드한 게임과 `BackgroundTest`에는 영향 없음) | **안 해도 됩니다** - 무시해도 되는 오류입니다. 없애려면 `ActionTest` 씬 → `Hierarchy`에서 `JumpButton` 선택 → `Inspector`의 `Mobile Touch Button` → `On Press` 목록의 줄을 선택하고 `-` → Ctrl+S |
| `261105` | 휴대폰에서 HUD · 컷신 버튼이 16:9 게임 화면 안으로 들어오도록 `UiAspectFrame.cs` 추가 | [W10 모바일 UI 화면 맞춤](https://github.com/hansung-game1/game-p-docs/blob/main/%EC%A3%BC%EC%B0%A8%EB%B3%84%EC%88%98%EC%97%85/W10_1%EC%B0%A8_%EB%B9%8C%EB%93%9C%28UI%ED%99%94%EB%A9%B4%EB%A7%9E%EC%B6%A4%29.md) 문서대로 파일 하나를 넣으면 됩니다 |
| `260909` | 학기 시작 버전 | - |

> **내 `README.md` 의 숫자가 이보다 낮아도 위 표대로 했으면 원본과 같은 상태입니다.** 숫자는 저장소를 만든 날 그대로 남으므로 직접 고치지 않아도 됩니다.

Unity 2022 LTS 기반 2D 사이드 스크롤 액션게임 수업용 템플릿 저장소입니다.

## ▶ 수업 문서는 여기 있습니다

### **https://github.com/hansung-game1/game-p-docs**

**설치 방법부터 주차별 과제까지 전부 그쪽에 있습니다.** 로그인 없이 열리고, 핸드폰에서도 봅니다.

**이 저장소에는 문서를 넣어두지 않습니다.** 복사해 간 시점에 멈춰 있는 사본을 보고 "설명이 수업 때랑 다른데요?" 하는 일을 막기 위해서입니다. **문서는 항상 위 주소가 최신입니다.**

## 목적

학생들은 프로그래밍보다 그래픽 리소스 제작과 Unity 템플릿 적용을 중심으로, 동일한 게임 시스템을 각자 다른 그래픽 스타일로 완성합니다.

## 기본 조건

- PC(Windows) + 모바일(Android), 1920x1080
- 2D 사이드 스크롤 액션게임
- 스테이지 1개, 약 3분 플레이 (스테이지2·3은 심화용으로 이미 들어 있음)
- 패럴렉스 배경
- 주인공 1명, 몬스터 3종

## 폴더 안내

- **저장소 루트 자체가 Unity 프로젝트 폴더입니다** (`Assets/`, `Packages/`, `ProjectSettings/`가 바로 최상단에 있음) — Unity Hub에서 이 폴더를 그대로 열면 됩니다
- **`Assets/_Project/04_Art/StudentReplace`** — 학생이 그림을 넣는 곳
- **`Assets/_Project/06_Audio`** — 학생이 사운드를 넣는 곳

**두 곳 모두 폴더마다 `readme.txt`가 들어 있고, 정확한 파일명과 픽셀 규격이 적혀 있습니다.** 작업을 시작할 때 그 폴더의 `readme.txt`부터 여세요.

## 처음이라면

수업 문서의 **[시작하기 4부작](https://github.com/hansung-game1/game-p-docs#처음-오셨다면--시작하기-4부작)** 을 순서대로 따라오시면 됩니다. Unity 설치부터 이 프로젝트를 여는 것까지입니다.
