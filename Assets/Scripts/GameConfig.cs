namespace SaveUs
{
    public static class GameConfig
    {
        public const string KirbyPassword   = "1234";
        public const string PikachuPassword = "5678";
        public const int    PasswordLength  = 4;

        public const string StartSceneName = "StartScene";
        public const string IntroSceneName = "IntroScene";
        public const string MainSceneName  = "MainScene";

        public const float IntroDuration = 3f;

        // 엔딩 영상 파일명 (Assets/Video/ 폴더 기준)
        public const string EndingVideoFileName = "Ending.mp4";
    }
}