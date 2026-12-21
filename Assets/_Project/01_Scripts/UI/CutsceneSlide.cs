using UnityEngine;
using UnityEngine.Video;

namespace GameProject.UI
{
    /// <summary>
    /// One entry in IntroCutsceneController's slide sequence - either a static image or a video
    /// clip, never both. 어느 쪽인지는 video 필드가 채워져 있는지로 판단(IsVideo) - 별도 enum/토글
    /// 없이, 폴더 스캔 시점에 파일 확장자(.png vs .mp4)로 자동 결정됨(IntroCutsceneSceneBuilder /
    /// EndingCutsceneSceneBuilder의 LoadSlides 참고). 슬라이드 단위로 그림/영상 자유 혼합 가능하고
    /// 순서는 파일명 뒤 번호로 학생이 직접 정함(사용자 확정, 2026-08-15).
    /// </summary>
    [System.Serializable]
    public class CutsceneSlide
    {
        public Sprite image;
        public VideoClip video;

        /// <summary>겨울특강판: 영상 파일 이름 끝이 _loop 이면 true (예: cutscene03_loop.mp4). 그 장에서는 Next를
        /// 누를 때까지 영상을 반복 재생한다. false면 지금처럼 한 번 재생하고 마지막 프레임에서 멈춘다.
        /// 경고등 깜빡임, 눈 깜빡임처럼 짧은 동작을 길게 늘인 영상 없이 계속 보여주려고 넣음.</summary>
        public bool loop;

        public bool IsVideo => video != null;
    }
}
