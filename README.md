# MyGift

선물하려고 만든 착시 길찾기 퍼즐 게임. 등각 시점이라 화면에서 이어져 보이는 길은 실제로도 걸어갈 수 있다. 바퀴를 돌리고 발판을 밀어서 길을 이어 주고, 끝에 있는 선물까지 걸어가면 한 장이 끝난다. 전부 20장.

| | | |
|:-:|:-:|:-:|
| ![5장](docs/screenshots/stage_05.png) | ![12장](docs/screenshots/stage_12.png) | ![16장](docs/screenshots/stage_16.png) |
| ![15장](docs/screenshots/stage_15.png) | ![19장](docs/screenshots/stage_19.png) | ![20장](docs/screenshots/stage_20.png) |

Unity 6.3 LTS(6000.3.30f1), URP, Input System. Windows용.

## 실행

Unity Hub로 폴더를 열고 Play를 누르면 된다. Play를 누르면 항상 `Assets/Scenes/Game.unity`로 시작하게 해 뒀다. 씬이 없으면 에디터를 열 때 알아서 만든다. 처음 열 때는 Library를 새로 만드느라 몇 분 걸린다.

빌드는 메뉴의 **MyGift → Build Windows**. `Builds/Windows/MyGift.exe`로 나온다.

## 조작

- 클릭: 그 칸까지 걸어간다
- 바퀴 드래그: 회전 장치를 돌린다
- 손잡이 드래그: 뗏목이나 엘리베이터를 민다
- 발판: 밟으면 연결된 장치가 움직인다
- `Esc` 메뉴(장 선택, 소리, 종료) · `R` 다시 하기 · `H` 힌트

에디터에서는 `N`/`B`로 다음/이전 장으로 넘길 수 있다. 진행 상황은 PlayerPrefs에 저장되고, **MyGift → Reset Progress**로 지운다.

빌드한 exe에는 옵션이 두 개 있다. `-mygift-level 7`은 7장부터 시작한다. `-mygift-shots <폴더>`는 모든 장의 스크린샷을 찍고 꺼진다. 위 스크린샷도 이걸로 찍었다.

## 어떻게 돌아가나

씬에는 `GameRoot` 하나만 있고, 레벨은 전부 코드로 조립한다. 한 장이 `LevelDefinition` 클래스 하나다.

길 연결은 `PathGraph`가 맡는다. 블록마다 가장자리(포트)가 있고, 두 포트가 마주 보고 맞닿으면 이어진다. 착시 연결은 같은 규칙을 화면 좌표로 적용한 것이다. 카메라가 `(1,1,1)` 방향에서 내려다보기 때문에 높이가 달라도 화면에서 같은 자리면 잇는다. 아무 데나 이어지면 곤란해서 `MarkIllusion`으로 표시한 칸끼리만 잇는다. 장치가 움직이는 동안 그 위의 칸은 끊어 두었다가, 멈추면 그래프를 다시 만든다.

```
Assets/Scripts/
  Core/        시점(Iso), 칸(WalkNode), 길 그래프(PathGraph)
  Mechanisms/  회전 장치, 이동 장치, 손잡이, 발판
  Gameplay/    GameRoot, Player, CameraRig, InputRouter
  Level/       LevelBuilder, LevelCatalog, 팔레트, Levels/ (스테이지 20개)
  Visual/      머티리얼, 메시, 소품, 날씨 효과
  UI/ Audio/ Editor/
```

## 스테이지 추가

`Levels/`에 클래스를 하나 만들고 `LevelCatalog`에 넣으면 끝이다.

```csharp
public class Level21_Example : LevelDefinition
{
    public override string Title => "예시";
    public override string Hint => "손잡이를 돌려 보세요";
    public override string ClearMessage => "클리어하면 보여 줄 말";
    public override Palette Palette => Palette.Mist;

    public override void Build(LevelBuilder b)
    {
        var p = b.Pal;
        b.Fill(V(0, 0, 0), V(2, 0, 2), p.Ground);        // 바닥
        var bar = b.Rotator(V(4, 0, 1), Vector3.up);       // 회전 다리
        b.Fill(V(4, 0, 0), V(4, 0, 2), p.Moving, bar.transform);
        b.Handle(V(0, 1, 0), bar);                         // 바퀴
        b.Block(V(6, 0, 1), p.Path);
        b.PlayerStart(V(0, 0, 2));
        b.Goal(V(6, 0, 1));
    }
}
```

자주 쓰는 것은 `Block`, `Fill`, `Stairs`, `Rotator`, `Slider`, `Handle`, `SlideHandle`, `Plate`, `MarkIllusion`, `PlayerStart`, `Goal` 정도다. 날씨나 바다, 오로라 같은 건 `Env`로 켠다. 각 함수 설명은 `LevelBuilder.cs`에 있다.

## 에셋

이 저장소에 있는 건 전부 직접 만들었다. 캐릭터, 레벨, 셰이더, 스크립트 모두.

개인용 빌드에서는 외부 모델(`Resources/Models`)과 음악·효과음(`Resources/Audio`)을 쓰는데, 라이선스 때문에 저장소에는 넣지 않았다(.gitignore). 없으면 구름과 크리스털은 코드로 만든 모양으로 대신 그리고, 소리는 코드로 만든 종소리와 틱 소리만 난다. 위 스크린샷도 이 상태로 찍었다.
