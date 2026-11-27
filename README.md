<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/header-dark.svg">
  <img src="images/header-light.svg" alt="Fire Evacuation: Unity training simulator" width="100%">
</picture>

<p align="center">
  <a href="https://soz1p.github.io/jeon-sojin-portfolio/#p-fire"><b>Portfolio (KO)</b></a> &nbsp;·&nbsp; <a href="https://soz1p.github.io/jeon-sojin-portfolio/?lang=en#p-fire"><b>Portfolio (EN)</b></a> &nbsp;·&nbsp; <a href="presentation/fire-evacuation.pdf"><b>Presentation (PDF)</b></a>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity%202022.3-d65538?style=flat-square" alt="Unity 2022.3"> <img src="https://img.shields.io/badge/C%23-d65538?style=flat-square" alt="C#"> <img src="https://img.shields.io/badge/3D%20Simulation-d65538?style=flat-square" alt="3D Simulation">
</p>

> **핵심 기여** &nbsp; 화재 확산과 사용자의 신고·대피 행동을 연동한 Unity 교육용 시뮬레이터를 개발했습니다.

<p align="center"><img src="images/fire-23.jpg" alt="야외 산불 속 대피 장면" width="760"></p>
<p align="center"><sub>발표자료 · 야외 산불 속 대피 장면</sub></p>

## At a glance

| 2023.09 | 2인 팀 | Indoor · Outdoor |
| :---: | :---: | :---: |
| 가상현실 과목 | 이영재 · 전소진 | 대피 시나리오 |

## STAR

| | |
| :-- | :-- |
| **S · T** · 상황과 과제 | 실제 화재 상황에서의 올바른 신고·대피 행동을 가상 환경에서 체험할 수 있는 교육 시나리오를 만들어야 했습니다. |
| **A** · 내가 한 일 | • **3D 환경** · 야외 산악 지형 및 대피 시나리오 구성<br>• **이벤트 로직** · 화재 확산, 플레이어 높이에 따른 119 신고 지점(CallBox) 생성<br>• **상태 및 장면 관리** · 실내·야외 전환, 사망 시 장면 처리, 체력 감소<br>• **UI** · 그라데이션 체력 바, 화재 행동 강령 안내판 |
| **R** · 결과 | 실내·야외 화재 대피 교육 프로토타입을 완성하고, 현실의 상황을 이벤트·상태·UI로 옮기는 시뮬레이션 설계 경험을 쌓았습니다. |

## Scenario

1. 시작 화면에서 실내 또는 야외 시나리오를 고릅니다.
2. 화재가 번지는 동안 플레이어의 체력이 줄어듭니다.
3. 야외에서는 플레이어의 높이에 맞춰 생성되는 신고 지점을 찾아 119에 신고합니다.
4. 신고 후 안전하게 대피하면 생존, 체력이 다하면 실패 장면으로 전환됩니다.

<p align="center"><img src="images/fire-24.jpg" alt="야외 신고 후 생존" width="760"></p>
<p align="center"><sub>발표자료 · 야외: 신고 후 생존</sub></p>

## Code map

| 영역 | 스크립트 (`Assets/Scripts/`) |
| --- | --- |
| 화재 확산 | `chsOutdoorFireSpawn` |
| 신고 지점 | `cshOutdoorCall` |
| 플레이어 · 체력 | `cshOutdoorCharacter`, `cshOutdoorPlayerHP` |
| 장면 흐름 | `cshSceneStart`, `cshSceneOutdoor`, `cshSceneChange` |
| 안내 텍스트 UI | `cshTextEdit` |

## Team & source scope

이영재 · 전소진 (2인 팀). 실내·야외 시뮬레이션은 팀 전체 결과이며, 전소진의 담당 범위는 야외 장면과 장면 흐름입니다.

`Assets/`에는 게임플레이 C# 스크립트만 제공합니다. 팀 공동 작업 결과이며 모든 스크립트를 전소진이 단독 작성했다는 의미는 아닙니다. 외부 Unity 에셋·SDK·장면·프리팹은 포함하지 않아 코드 열람용이며 완전한 실행 프로젝트가 아닙니다. 외부 그래픽 및 사운드 에셋의 권리는 각 제작자에게 있습니다. 발표자료의 학번은 제거했습니다.

---

<sub>전소진 · Jeon Sojin · Graphics Engineer &nbsp;|&nbsp; <a href="https://soz1p.github.io/jeon-sojin-portfolio/">Portfolio</a> · <a href="https://github.com/soz1p">GitHub</a> · <a href="https://www.linkedin.com/in/soz1p">LinkedIn</a> · jeonsoz1p@gmail.com</sub>
