# JudgmentTileColor (BETA)

플레이 중 밟은 타일을 판정에 따라 색칠하는 A Dance of Fire and Ice용 Unity Mod Manager 모드입니다.

런타임 클래스 AI 사용 (AI 의존도 없앨거임)

UMM 설정의 추가 버튼으로 판정과 HEX 색상(예시 `#FF8800`)을 지정할 수 있습니다. 목록은 비어 있는 상태에서 시작하며, 행을 제거하면 해당 판정의 색상 표시가 꺼집니다. 커스텀 범위는 설정에 저장할 수 있으며 플레이에는 기본 판정 규칙이 적용됩니다.

판정 색상이 적용된 타일은 설정한 색상의 네온 빛을 내고 착지 시점의 위치에 고정됩니다. 판정 색상과 네온 효과는 설정 변경·재시작·되감기·레벨 종료 또는 모드 비활성화 시 초기화됩니다.

## 설치

`dist/JudgmentTileColor.zip`을 Unity Mod Manager로 설치하거나, 압축 파일의 내용을 게임의 `Mods/JudgmentTileColor` 폴더에 넣으세요.

기존 `JudgmentTiles`를 설치했다면 새 패키지를 설치하기 전에 UMM에서 이전 모드를 제거하세요. 모드 ID가 바뀌므로 기존 설정은 새 버전으로 자동 이전되지 않습니다.

## 빌드

Visual Studio MSBuild와 .NET Framework 4.8 개발자 팩이 필요합니다. UMM이 설치된 ADOFAI 경로를 지정하면 루트의 프로젝트를 빌드하고 `dist`에 설치용 ZIP을 생성합니다.

```powershell
.\build.ps1 -GameDirectory 'D:\SteamLibrary\steamapps\common\A Dance of Fire and Ice'
```
