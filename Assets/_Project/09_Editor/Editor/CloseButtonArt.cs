using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 겨울특강판(2026-12): 팝업 닫기(X)를 <b>보이는 버튼 그림</b>으로 만든다.
///
/// <para>전에는 CloseHitArea 가 투명한 클릭 영역뿐이고 X는 팝업 그림 안에 그려져 있었다. 학생이 팝업을
/// 다시 그리면서 X를 빠뜨리면 닫기 버튼이 안 보였고(2026-2 이지효), 타이틀에서 옮긴 클릭 영역이 스테이지의
/// 일시정지 팝업에는 반영되지 않아 X 그림과 어긋났다(8명). 이제 X는 팝업 그림과 따로인
/// button_close_normal / hover / click.png 이고, 이 그림이 있는 자리가 곧 눌리는 자리다.</para>
///
/// <para>타이틀 씬 빌더, 일시정지 메뉴 도구가 같이 쓴다. 오브젝트 이름(CloseHitArea)은 수업 문서와
/// Sync 도구가 이름으로 찾기 때문에 그대로 둔다.</para>
/// </summary>
public static class CloseButtonArt
{
    public const string ArtPath = "Assets/_Project/04_Art/StudentReplace/UI/Title";
    private static readonly Vector2 FallbackSize = new Vector2(100f, 100f);

    public static void Apply(GameObject closeObject)
    {
        var image = closeObject.GetComponent<Image>();
        var button = closeObject.GetComponent<Button>();
        if (image == null || button == null)
        {
            return;
        }

        var normal = Load("button_close_normal");
        var hover = Load("button_close_hover");
        var pressed = Load("button_close_click");

        image.sprite = normal;
        image.color = Color.white;
        image.preserveAspect = true;
        image.raycastTarget = true;

        var rect = closeObject.GetComponent<RectTransform>();
        rect.sizeDelta = normal != null ? new Vector2(normal.rect.width, normal.rect.height) : FallbackSize;

        button.targetGraphic = image;
        button.transition = Selectable.Transition.SpriteSwap;
        button.spriteState = new SpriteState
        {
            highlightedSprite = hover,
            pressedSprite = pressed,
            selectedSprite = normal,
            disabledSprite = normal,
        };

        // 키보드 선택 상태가 남아 X가 계속 눌린 그림으로 보이지 않게
        var navigation = button.navigation;
        navigation.mode = Navigation.Mode.None;
        button.navigation = navigation;
    }

    private static Sprite Load(string name)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtPath}/{name}.png");
    }
}
