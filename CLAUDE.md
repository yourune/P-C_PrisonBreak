# 프로젝트: SaveUs

## 게임 개요
닌텐도 캐릭터(커비, 피카츄)가 쿠파에게 잡혀 야외 숲 케이지에 각각 갇혀있다.
플레이어들은 현실에서 4자리 비밀번호를 찾아 입력해 캐릭터를 구출한다.
초등학생 대상 교육용 게임. 팀을 나눠 어느 팀이 먼저 비밀번호를 맞추는지 경쟁한다.

## 게임 흐름
1. 게임 시작 → 인트로 영상 재생 (20~30초)
2. 영상 종료(또는 스킵) → 메인 게임 화면 진입
3. 화면 2분할: 왼쪽(커비 케이지) / 오른쪽(피카츄 케이지)
4. 각 케이지마다 4자리 숫자 입력 UI
5. 양쪽 모두 정답 입력 시 → 클리어 연출

## 씬 구성
- IntroScene: 영상 재생 + 스킵 버튼
- MainScene: 2분할 게임 화면

## 캐릭터 처리
- 현재: 둥근 메쉬(Sphere)로 커비(분홍), 피카츄(노랑) 대체
- 추후: 외부 모델 파일로 교체 예정
- 교체 방법: CharacterPlaceholder 오브젝트 하위에 모델 넣으면 자동 적용
- 캐릭터는 idle 상태만 (애니메이션 불필요)

## 비주얼 스타일
- 닌텐도 스타일 Toon/Cel 쉐이더 적용
- 배경: 야외 숲, 케이지(철창) 형태의 감옥
- 풀(Grass): Vertex Shader로 살랑살랑 흔들리는 효과
- 전체적으로 밝고 귀여운 톤

## 비밀번호 시스템
- 각 케이지마다 4자리 숫자 비밀번호 독립적으로 관리
- 비밀번호 값은 GameConfig.cs에서 상수로 관리 (쉽게 수정 가능)
- 기본값: 커비 1234, 피카츄 5678 (테스트용)
- 입력 UI: 숫자 버튼 0~9 + 백스페이스 + 확인 버튼

## 인트로 영상
- Assets/Video/intro.mp4 경로 사용
- 더미 영상 없을 경우 3초 검정화면으로 대체
- 우측 상단 "SKIP" 버튼으로 스킵 가능

## 파일 구조
```
Assets/
├── Scripts/
│   ├── GameConfig.cs
│   ├── IntroManager.cs
│   ├── GameManager.cs
│   ├── CageController.cs
│   └── PasswordInput.cs
├── Shaders/
│   ├── ToonShader.shadergraph
│   └── GrassShader.shadergraph
├── Prefabs/
│   ├── CagePrefab.prefab
│   ├── CharacterPlaceholder_Kirby.prefab
│   └── CharacterPlaceholder_Pikachu.prefab
├── Video/
│   └── intro.mp4
└── Scenes/
    ├── IntroScene.unity
    └── MainScene.unity
```

## 기술 스펙
- 유니티 버전: Unity 6.3 LTS
- 렌더 파이프라인: URP (Universal Render Pipeline)
- 템플릿: Universal 3D
- 언어: C#
- 네임스페이스: SaveUs
- 주석: 한국어
- UI 기준 해상도: 1920x1080 (Scale With Screen Size)

## 주의사항
- 비밀번호는 GameConfig.cs 한 곳에서만 수정
- 캐릭터 교체 시 CharacterPlaceholder 하위 오브젝트만 교체
- 쉐이더는 반드시 URP 기준으로 작성 (Built-in 쉐이더 사용 금지)
- Shader Graph 또는 URP Custom Lit 방식 사용
