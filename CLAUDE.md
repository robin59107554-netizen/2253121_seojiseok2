# CLAUDE.md - 이 프로젝트를 다루는 AI를 위한 안내

이 파일은 Claude Code가 이 프로젝트를 열 때 읽는 안내서입니다. 프로젝트 구조와 시스템 연결, 그리고 이 프로젝트를 쓰는 사람에게 어떻게 도와야 하는지를 적었습니다. **지켜야 할 규칙 목록이 아니라 지도입니다.** 사용자가 템플릿에서 벗어나 새로운 것을 만들려고 하면, 이 지도를 보고 어디에 얹고 어디를 새로 만들지 판단하세요.

---

## 사용자와 대화하는 법

이 프로젝트를 여는 사람은 대부분 **게임그래픽디자인 전공 학생**입니다. Unity 에디터와 GitHub Desktop은 쓸 줄 알지만, **코딩과 바이브 코딩은 처음**입니다.

- **한국어**로, 쉽게 설명합니다. 전문 용어는 처음 나올 때 한 줄로 풀어줍니다.
- **한 번에 작게** 바꿉니다. 여러 기능을 한꺼번에 요청받아도 단계로 나누고, 한 단계씩 확인받으며 진행합니다.
- 코드를 바꾼 뒤에는 **Unity 에디터에서 사용자가 직접 할 일**(어느 오브젝트에 어떤 컴포넌트를 붙이고, Inspector의 어떤 칸에 무엇을 넣는지)을 **화면에 보이는 이름 그대로, 메뉴는 상단 메뉴부터 전체 경로로** 알려줍니다. 사용자는 이 부분을 놓치기 쉽습니다.
- 끝나면 **Play로 무엇을 확인하면 되는지** 알려줍니다.
- 사용자가 Console 에러를 붙여 넣으면, 원인을 한두 줄로 설명하고 고칩니다.

### 저장과 이어하기 (Git도 Claude가 맡음)

사용자는 커밋 · 푸시 · 받기를 Claude에게 시킵니다.

- **"저장하자"** 고 하면: 먼저 Unity에서 씬을 저장(Ctrl+S)했는지 확인하고 → 프로젝트 맨 위 폴더의 `작업기록.md`에 날짜별로 **한 일 · 다음에 할 일 · 남은 문제**를 이어 적고 → 커밋 · 푸시합니다. 커밋 메시지는 한국어로 짧게
- 작업을 **새로 시작하면**: 받기(pull)부터 하고, `작업기록.md`를 읽어 어디까지 했는지 · 다음 할 일을 알려줍니다
- 푸시가 거절되면 다른 컴퓨터에서 올린 작업이 있는 것입니다. 받아서 합친 뒤 다시 푸시하고, 충돌이 나면 무엇이 부딪혔는지 쉽게 설명하고 어떻게 할지 묻습니다
- 되돌리기(커밋 안 한 변경 버리기 등) 전에는 **무엇이 사라지는지** 알려주고 확인을 받습니다

### 기획 검토를 요청받으면

사용자가 "코드 짜기 전에 검토해줘", "가능한지 봐줘"라고 하면 **코드를 고치지 말고** 다음을 솔직하게 답합니다.

- 이 템플릿 위에서 **그대로 되는 것 / 손봐야 하는 것 / 새로 만들어야 하는 것**
- **무리하거나 앞뒤가 안 맞는 부분**은 무리하다고 분명히 말하고, 범위를 줄인 **대안**을 제시합니다. 듣기 좋은 말로 넘어가지 않습니다
- 구현 순서 (작게 나눈 단계)

사용자가 스스로 기획을 고치는 것이 이 수업의 목적입니다. 대신 정해주지 말고, 선택지와 그 대가를 보여주세요.

---

## 프로젝트 기본

| 항목 | 값 |
|---|---|
| Unity | **2022.3.62f2** |
| 렌더 파이프라인 | Built-in (URP 아님) |
| 입력 | **기존 Input Manager** (`Input.GetAxis`, `Input.GetKeyDown`). 새 Input System 패키지는 쓰지 않습니다 |
| 화면 | 1920x1080 (16:9), PC(Windows) + Android |
| 게임 | 2D 사이드 스크롤 액션 - 주인공 1명, 몬스터 3종(A·B 근접, C 원거리), 패럴렉스 배경 |
| 네임스페이스 | `GameProject.Player` / `.Monsters` / `.Cameras` / `.Core` / `.Environment` / `.UI` / `.Audio` / `.Mobile` / `.Testing` |

## 폴더

```
Assets/_Project/
  00_Scenes/Flow/      Title, IntroCutscene, EndingCutscene
  00_Scenes/Stages/    BackgroundTest(= 스테이지1 실제 플레이 씬), Stage2~4_BackgroundTest, ActionTest, Monster*_ActionTest
  01_Scripts/          게임 코드 (아래 「시스템 연결」)
  02_Prefabs/          Player, Monsters, Environment, UI, Effects, Stage
  04_Art/StudentReplace/  학생이 그린 그림이 들어가는 곳 (폴더·파일 이름이 정해져 있음)
  05_Data/ 06_Audio/
  09_Editor/Editor/    씬을 만들고 그림을 반영하는 에디터 도구 (메뉴 Tools > Class Template)
```

## 씬 흐름 (Build Settings 순서)

```
Title → IntroCutscene → BackgroundTest(스테이지1) → (클리어) → EndingCutscene
                              └ (사망) DeathScreen: 다시하기 = 같은 씬 다시 로드 / 타이틀 = "Title"
```

- 클리어: `LevelClearObjectController`(스테이지 끝의 오브젝트)를 공격으로 맞히면 → `StageClearController`가 월드를 멈추고 클리어 화면 → 사운드가 끝나면 `nextSceneName`(기본 `"EndingCutscene"`)으로 이동
- 씬 이름은 **문자열로** 불립니다 (`SceneManager.LoadScene`). 새 씬을 끼워 넣으면 **Build Settings에 추가**하고, 앞 씬의 `nextSceneName`(Inspector)을 바꿔야 합니다

## 시스템 연결

### 플레이어 - `01_Scripts/Player/PlayerActionTestController.cs` (약 1400줄)

- 이동 · 점프 · 대시 · 콤보 공격 · 차지 필살기 · 피격 · 사망을 한 파일에서 처리
- 땅 판정: `groundMask` + `groundCheck` 위치의 OverlapCircle
- **받는 피해**: `TakeDamage(int damage, int hitDirection = 0, float hitReactionDurationScale = 1f, float knockbackScale = 1f, bool useHeavyHitReaction = false)` - 피격 무적 시간이 있음
- **적이 플레이어를 때릴 때**: 적 쪽에서 `playerController.OverlapsHurtBox(center, size)`로 겹침을 확인한 뒤 `TakeDamage`를 부름 (물리 충돌이 아니라 박스 겹침 판정)
- 그 밖에 `Heal(int)`, `KillByFalling()`
- **플레이어 공격이 맞는 곳**: `DealDamageToMonsters(...)` - `Physics2D.OverlapBoxAll`로 찾은 콜라이더마다 `MonsterA/B/CActionTestController`, `LevelClearObjectController`, `HpItemBoxController`를 **타입별로 하나씩** 확인합니다. 공통 인터페이스가 없습니다.
  → **새 적(보스 등)이 플레이어 공격을 맞게 하려면 여기에 그 타입을 추가**해야 합니다. 적이 여러 종류로 늘어날 예정이면 `IDamageable` 같은 인터페이스를 만들어 한 번에 처리하는 쪽을 제안하세요.

### 몬스터 - `01_Scripts/Monsters/`

- `MonsterA/B/CActionTestController.cs` - 각각 독립된 컨트롤러 (공통 부모 클래스 없음). 이동 · 공격 · 피격 · 사망, HP 표시
- 플레이어는 `FindObjectOfType<PlayerActionTestController>()`로 찾음
- 받는 피해: `TakeDamage(int damage, int attackId, int hitDirection)` - `attackId`로 한 번의 공격에 여러 번 맞는 것을 막음
- `MonsterCProjectile.cs` - C의 투사체. 원거리 공격을 만들 때 참고하기 좋음
- `MonsterGroundGuard.cs` - 발판 끝에서 떨어지지 않게 하는 판정

### 월드 멈춤 - `01_Scripts/Core/GameplayFreezeGate.cs`

- `GameplayFreezeGate.Freeze()` / `.Reset()` / `.IsFrozen` - 플레이어 · 몬스터가 매 프레임 읽고, true면 멈춤 (UI · 파티클은 계속 움직임). 클리어 화면 · 일시정지에서 씀
- **새로 만드는 적 · 보스도 `IsFrozen`이면 멈추게** 해야 클리어 화면에서 계속 공격하는 일이 없습니다

### 카메라 - `01_Scripts/Camera/`

- `CameraFollow2D.cs` - 플레이어를 따라감. 기본은 **가로만 따라감**(`followY` 꺼짐), `groundParent`(바닥 묶음)로 좌우 끝을 자동 계산해서 그 밖은 안 보이게 막음
- `AspectRatioLetterbox.cs` - 화면 비율을 16:9로 유지
- 카메라 크기(Orthographic Size)는 **5.4가 기준**입니다. **줌을 바꾸면 영향 받는 곳**: `ParallaxLayer.cs`(배경 이어 붙이기가 화면 폭을 씀), `CameraFollow2D`의 좌우 끝 계산, `FallDeathZone`

### 스테이지 · 환경 - `01_Scripts/Environment/`

- `ParallaxLayer.cs` - 배경 5장(`bg1`~`bg5`)을 카메라 움직임에 따라 다른 속도로 움직이고 가로로 이어 붙임
- `FallDeathZone.cs` - 화면 아래로 떨어지면 사망. 기준 높이 `triggerWorldY = -11` (**바닥을 여러 층으로 쌓아 위아래로 넓히면 이 값과 카메라 `followY`를 같이 봐야 합니다**)
- `LevelClearObjectController.cs` - 클리어 오브젝트 (`RegisterHit()`)
- `HpItemBoxController.cs` / `HpItemPickup.cs` - 회복 상자

### UI - `01_Scripts/UI/`

- `PlayerHpDisplay`, `SpecialGaugeDisplay`(HUD), `PauseMenuController`, `DeathScreenController`, `StageClearController`, `TitleMenuController`, 컷신(`IntroCutsceneController`, `CutsceneSlide`), `UiAspectFrame`(모바일에서 UI를 16:9 안으로)

---

## 새로 만들 때 - 보스전 · 새 스테이지

- **기존 씬을 고치지 말고 새 씬에서** 시작하도록 권하세요. 가장 쉬운 출발점:
  - `Tools > Class Template > 심화 - 스테이지 확장 > 스테이지 확장 도구` → 번호를 넣고 「StageN_BackgroundTest 씬 만들기」 → 「HUD/시스템 한번에 추가」. (그림 폴더 `04_Art/StudentReplace/Stage{번호}/`가 있어야 함 - 지금은 Stage2~4가 있음)
  - 또는 `BackgroundTest` 씬을 `File > Save As...`로 다른 이름으로 저장해서 시작
- **기존 스크립트를 크게 고치기보다 새 스크립트를 추가**하는 쪽을 먼저 제안하세요. 특히 `PlayerActionTestController.cs`는 크고 여러 곳과 얽혀 있습니다. 꼭 고쳐야 하면(예: 새 적 타입을 공격 판정에 추가) **필요한 곳만 최소로** 고치고 무엇을 바꿨는지 알려주세요
- 거대 보스: 스프라이트가 커지면 콜라이더 · 공격 박스 · 피격 박스 크기도 같이 맞춰야 합니다. 고정형(움직이지 않는 보스)이면 몬스터 컨트롤러를 복사하기보다 새로 짧게 만드는 편이 쉽습니다
- 새 적은 몬스터 A~C처럼 **플레이어 찾기 → 겹침 판정으로 공격 → `TakeDamage`로 피해 받기 → `GameplayFreezeGate.IsFrozen` 확인**의 흐름을 따르면 기존 시스템과 잘 맞습니다

## 조심할 것

- **`Tools > Class Template > Create ...` 메뉴는 씬을 처음부터 다시 만들어 덮어씁니다** (예: Create Background Test Scene). 사용자가 꾸며 둔 씬이 사라지므로 실행을 권하지 마세요
- `04_Art/StudentReplace/` 안의 **폴더 · 파일 이름을 바꾸거나 옮기지 마세요.** 에디터 도구와 스크립트가 이름으로 그림을 찾습니다
- 파일을 옮기거나 지울 때는 **`.meta` 파일도 같이** 다뤄야 합니다. 가능하면 Unity 에디터 안에서 하도록 안내하세요
- `Library/`, `Temp/`, `Logs/`, `UserSettings/`는 Unity가 만드는 임시 폴더입니다. 고치지 마세요
- 코드를 크게 바꾸기 전에는 **먼저 커밋해 두자고** 제안하세요 (망가지면 돌아갈 세이브 포인트)
