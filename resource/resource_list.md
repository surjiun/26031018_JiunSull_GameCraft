# 패링 액션 리소스 목록

경로는 `resource` 폴더 기준이며, 크기의 단위는 픽셀이다. 현재 포함된 리소스는 PNG 이미지 37개와 WAV 사운드 13개다.

## 배경

| 리소스 | 경로 | 이미지 크기 | 설명 |
|---|---|---|---|
| 메인 메뉴 배경 | `background/title_background.png` | 960×540 | 주황색 조명이 있는 어두운 창고 내부 배경 |
| 플레이 배경 | `background/stage_background.png` | 1920×540 | 왼쪽 하역 구역과 오른쪽 설비 구역, 양 끝 통로와 평평한 바닥으로 구성한 배경 |

## 메인 메뉴

| 리소스 | 경로 | 이미지 크기 | 설명 |
|---|---|---|---|
| 타이틀 로고 | `menu/title_logo.png` | 384×128 | PARRY ACTION 영문 로고 |
| 버튼 기본 | `menu/menu_button_normal.png` | 256×128 | 회색 테두리의 기본 버튼 |
| 버튼 선택 | `menu/menu_button_selected.png` | 256×128 | 주황색 테두리로 강조한 선택 상태 |
| 버튼 눌림 | `menu/menu_button_pressed.png` | 256×128 | 내부를 어둡게 표현한 눌림 상태 |

## 플레이어

| 리소스 | 경로 | 시트 크기 | 프레임 크기 | 프레임 수 | 설명 |
|---|---|---|---|---:|---|
| 기준 자세 | `player/player_base.png` | 192×192 | 192×192 | 1 | 메인 메뉴에 표시하는 검을 든 고정 자세 |
| 대기 | `player/player_idle.png` | 768×192 | 192×192 | 4 | 제자리에서 대기하는 동작 |
| 이동 | `player/player_move.png` | 1152×192 | 192×192 | 6 | 검을 들고 달리는 동작 |
| 공격 | `player/player_attack.png` | 1152×192 | 192×192 | 6 | 검을 휘두르는 공격 동작 |
| 패링 | `player/player_parry.png` | 384×192 | 192×192 | 2 | 검으로 공격을 받아내는 동작 |
| 사망 | `player/player_dead.png` | 1536×192 | 192×192 | 8 | 뒤로 쓰러져 바닥에 눕는 동작 |

플레이어 시트는 투명 배경의 가로 한 줄이며, 총 27프레임이다.

## 근접형 적

| 리소스 | 경로 | 시트 크기 | 프레임 크기 | 프레임 수 | 설명 |
|---|---|---|---|---:|---|
| 기준·대기 자세 | `enemy/enemy_melee_base.png` | 192×192 | 192×192 | 1 | 붉은 작업복과 검은 마스크를 착용하고 J자 빠루를 든 근접형 적 |
| 이동 | `enemy/enemy_melee_move.png` | 1152×192 | 192×192 | 6 | 빠루를 들고 걷는 반복 동작 |
| 공격 예고 | `enemy/enemy_melee_attack_ready.png` | 192×192 | 192×192 | 1 | 빠루를 어깨 뒤로 들어 올린 준비 자세 |
| 공격 | `enemy/enemy_melee_attack.png` | 768×192 | 192×192 | 4 | 빠루를 아래로 휘두르고 마무리하는 단발 동작 |
| 무력화 | `enemy/enemy_melee_stunned.png` | 384×192 | 192×192 | 2 | 패링에 튕겨 상체가 뒤로 젖혀지는 동작과 유지 자세 |

근접형 적 시트는 투명 배경의 가로 한 줄이며, 기본 방향은 오른쪽이다. 총 14프레임이다.

## 원거리형 적과 투사체

| 리소스 | 경로 | 시트 크기 | 프레임 크기 | 프레임 수 | 설명 |
|---|---|---|---|---:|---|
| 기준 자세 | `enemy/enemy_ranged_base.png` | 192×192 | 192×192 | 1 | 청회색 작업복과 공압 발사기를 든 원거리형 적 |
| 대기 | `enemy/enemy_ranged_idle.png` | 768×192 | 192×192 | 4 | 발사기를 내린 제자리 대기 |
| 이동 | `enemy/enemy_ranged_move.png` | 1536×192 | 192×192 | 8 | 발사기를 들고 걷는 동작 |
| 공격 예고 | `enemy/enemy_ranged_attack_ready.png` | 576×192 | 192×192 | 3 | 발사기를 들어 조준하는 동작 |
| 공격 | `enemy/enemy_ranged_attack.png` | 768×192 | 192×192 | 4 | 발사 반동과 마무리 동작 |
| 일반 탄 | `enemy/enemy_ranged_projectile.png` | 48×32 | 48×32 | 1 | 주황색 투사체 |
| 반사 탄 | `enemy/enemy_ranged_reflected.png` | 48×32 | 48×32 | 1 | 패링으로 반사된 청록색 투사체 |

## 돌진형 적

| 리소스 | 경로 | 시트 크기 | 프레임 크기 | 프레임 수 | 설명 |
|---|---|---|---|---:|---|
| 기준 자세 | `enemy/enemy_dash_base.png` | 192×192 | 192×192 | 1 | 올리브색 작업복과 회색 어깨 보호대를 착용한 돌진형 적 |
| 대기 | `enemy/enemy_dash_idle.png` | 768×192 | 192×192 | 4 | 제자리에서 숨을 고르는 동작 |
| 이동 | `enemy/enemy_dash_move.png` | 1536×192 | 192×192 | 8 | 무거운 걸음으로 접근하는 동작 |
| 돌진 예고 | `enemy/enemy_dash_attack_ready.png` | 384×192 | 192×192 | 2 | 몸을 낮춰 돌진 방향을 예고하는 자세 |
| 돌진 | `enemy/enemy_dash_attack.png` | 1152×192 | 192×192 | 6 | 어깨를 앞세우고 달리는 동작 |
| 무력화 | `enemy/enemy_dash_stunned.png` | 384×192 | 192×192 | 2 | 패링에 막혀 뒤로 젖혀지는 자세 |

## 플레이 화면 UI

| 리소스 | 경로 | 이미지 크기 | 설명 |
|---|---|---|---|
| 체력 바 틀 | `ui/ui_health_bar.png` | 180×24 | 플레이어 HUD와 적 머리 위 체력 바가 공유하는 회색 테두리 |
| 패링 바 틀 | `ui/ui_parry_bar.png` | 152×24 | 작은 테두리와 어두운 내부. 패링 재사용 대기 상태를 표시하는 틀 |

## 전투 이펙트

| 리소스 | 경로 | 시트 크기 | 프레임 크기 | 프레임 수 | 설명 |
|---|---|---|---|---:|---|
| 검 휘두름 궤적 | `effects/effect_attack.png` | 768×192 | 192×192 | 4 | 흰색·청회색 검 궤적이 짧아지며 사라지는 효과 |
| 패링 성공 불꽃 | `effects/effect_parry_success.png` | 384×192 | 192×192 | 2 | 패링 성공을 표현하는 금색 금속 불꽃 |

## 결과 화면

| 리소스 | 경로 | 이미지 크기 | 설명 |
|---|---|---|---|
| 결산 패널 | `result/ui_result_panel.png` | 544×376 | 승패 문구·처치 수·플레이 시간·버튼이 올라가는 금속 테두리 패널 |
| 승리 문구 | `result/ui_stage_clear.png` | 384×96 | 밝은 금색 STAGE CLEAR 문구 |
| 패배 문구 | `result/ui_game_over.png` | 384×96 | 붉은색 GAME OVER 문구 |

## 사운드

| 리소스 | 경로 | 길이 | 설명 |
|---|---|---|---|
| 배경음악 | `audio/bgm/background.wav` | 38.400초 | Assembly Not Required — 어두운 창고 액션용 신스웨이브 배경음악 |
| 버튼 클릭 | `audio/sfx/button_click.wav` | 0.100초 | 메뉴 버튼을 누를 때 나는 짧은 클릭음 |
| 검 휘두름 | `audio/sfx/sword_swing.wav` | 0.581초 | 공격의 유효 구간이 시작될 때 나는 검 휘두름 |
| 패링 동작 | `audio/sfx/parry_start.wav` | 0.544초 | 패링 자세를 잡는 짧은 검 동작음 |
| 패링 성공 | `audio/sfx/parry_success.wav` | 1.324초 | 공격을 받아냈을 때 나는 금속 충돌음 |
| 적 발사 | `audio/sfx/enemy_fire.wav` | 0.247초 | 원거리 적이 탄을 생성할 때 나는 짧은 발사음 |
| 플레이어 피격 | `audio/sfx/player_hit.wav` | 0.190초 | 플레이어 체력이 줄 때 나는 짧은 몸통 타격음 |
| 돌진 예고 | `audio/sfx/dash_ready.wav` | 0.540초 | 돌진형이 멈춰 힘을 모으기 시작할 때 나는 상승음 |
| 돌진 시작 | `audio/sfx/dash_charge.wav` | 0.330초 | 돌진형이 앞으로 움직이기 시작할 때 나는 바람 소리 |
| 플레이어 사망 | `audio/sfx/player_death.wav` | 0.571초 | 쓰러지는 동작에 맞춰 몸이 바닥에 닿는 소리 |
| 검 명중 | `audio/sfx/enemy_sword_hit.wav` | 0.280초 | 플레이어의 검이 적에게 명중할 때 나는 짧은 베임 소리 |
| 반사 탄 명중 | `audio/sfx/enemy_hit.wav` | 0.320초 | 반사 탄이 적에게 명중할 때 나는 둔탁한 타격음 |
| 적 사망 | `audio/sfx/enemy_death.wav` | 0.274초 | 적이 체력 0으로 사라질 때 마지막 명중음 뒤에 이어지는 짧은 충격음 |

### 사운드 출처 및 라이선스

| 게임 파일 | 원본 파일 | 제작자 | 출처 | 라이선스 |
|---|---|---|---|---|
| `audio/bgm/background.wav` | `assembly_not_required.ogg` | AndyGun11 | [Assembly Not Required](https://opengameart.org/content/assembly-not-required-dark-synthwave-electronic-body-music) | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) |
| `audio/sfx/button_click.wav` | `Audio/click_001.ogg` | Kenney | [Interface Sounds](https://kenney.nl/assets/interface-sounds) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `audio/sfx/sword_swing.wav` | `sword.4.ogg` | StarNinjas | [20 Sword Sound Effects](https://opengameart.org/content/20-sword-sound-effects-attacks-and-clashes) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `audio/sfx/parry_start.wav` | `sword.6.ogg` | StarNinjas | [20 Sword Sound Effects](https://opengameart.org/content/20-sword-sound-effects-attacks-and-clashes) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `audio/sfx/parry_success.wav` | `sword_clash.6.ogg` | StarNinjas | [20 Sword Sound Effects](https://opengameart.org/content/20-sword-sound-effects-attacks-and-clashes) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `audio/sfx/enemy_fire.wav` | `Audio/laserSmall_001.ogg` | Kenney | [Sci-fi Sounds](https://kenney.nl/assets/sci-fi-sounds), [재배포 출처](https://github.com/manuel-palacio/brickstorm/blob/main/CREDITS.md) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `audio/sfx/player_hit.wav` | `Punch (1)` 공개 미리 듣기 | johnfolker | [Punch (1)](https://freesound.org/people/johnfolker/sounds/269233/) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `audio/sfx/dash_ready.wav` | `kenney-digital-powerup1.ogg` | Kenney | [Digital Audio](https://kenney.nl/assets/digital-audio), [재배포 출처](https://github.com/Barty-Bart/motion-graphics/blob/main/skills/sound-effects/LICENSES.md) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `audio/sfx/dash_charge.wav` | `whoosh.ogg` | qubodup | [Whoosh](https://freesound.org/people/qubodup/sounds/60013/), [재배포 출처](https://github.com/Barty-Bart/motion-graphics/blob/main/skills/sound-effects/LICENSES.md) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `audio/sfx/player_death.wav` | `Body Fall Over.wav` 공개 미리 듣기 | raubana | [Body Fall Over.wav](https://freesound.org/people/raubana/sounds/82027/) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `audio/sfx/enemy_sword_hit.wav` | `Hit Impact Sword` 공개 미리 듣기 | CogFireStudios | [Hit Impact Sword](https://freesound.org/people/CogFireStudios/sounds/547035/) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `audio/sfx/enemy_hit.wav` | `impactPunch_heavy_001.ogg` | Kenney | [Impact Sounds](https://kenney.nl/assets/impact-sounds), [재배포 출처](https://github.com/receptron/jinglescript/blob/main/samples/sfx/SOURCES.md) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `audio/sfx/enemy_death.wav` | `thud.wav` 공개 미리 듣기 | OtisJames | [thud.wav](https://freesound.org/people/OtisJames/sounds/215162/) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |

- BGM 저작자 표시: **Assembly Not Required by AndyGun11**.
- 변경 사항: 배포용 음원을 PCM 16비트 WAV로 맞추고 음량을 조정했다. 돌진 예고음과 돌진 시작음은 길이와 끝부분을 조정했다. 플레이어 피격음은 몸통 타격 구간을 잘라내고 저음 울림과 날카로운 고음을 줄였다. 사망음은 충격 구간을 정리하고 앞부분에 무음을 더했다. 검 명중음과 반사 탄 명중음의 음량을 낮췄다.
- 원저작자가 이 게임을 보증하거나 후원한다는 의미는 아니다.
- BGM은 CC BY 4.0에 따라 저작자·출처·라이선스 링크·변경 사항을 표시한다. 효과음은 CC0 1.0이며, 출처도 함께 기록한다.
- 배경음은 메뉴·플레이·결과 화면에서 같은 파일을 이어 반복 재생한다. `parry_start`는 자세를 잡는 동작음이며, 금속 충돌음인 `parry_success`는 패링 성공 시에만 재생한다.
- 음원 교체 시 확장자만 바꾸지 말고 실제 PCM WAV 파일을 사용하며, 이 목록의 출처·라이선스·변경 사항도 갱신한다.
- 이 문서는 빌드·배포 시 `resource/resource_list.md`로 함께 복사한다.
