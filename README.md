# Asteroid Rush

## 1. 소개
<img width="300" height="564" alt="image" src="https://github.com/user-attachments/assets/e758d766-0d66-4cba-b0dd-6114c439f593" />
<img width="300" height="568" alt="image" src="https://github.com/user-attachments/assets/c98a8dcd-1056-4ee2-ae04-ab3302f7a0b0" />
<img width="300" height="568" alt="image" src="https://github.com/user-attachments/assets/a23fe7e1-4e04-4bdc-8d72-14d5a3310c32" />


Asteroid Rush는 우주 공간을 배경으로 소행성을 공격하고, 획득한 재화를 사용해 캐릭터와 무기를 강화하는 2D 방치형 슈팅 게임입니다.

### 레퍼런스 게임

#### Cat Gunner

- Google Play: <https://play.google.com/store/apps/details?id=com.Chodun.CatGunner>
- App Store: <https://apps.apple.com/kr/app/id6764201639>
- 본 프로젝트는 Cat Gunner의 핵심 게임 플레이 및 성장 시스템을 참고하여 제작했습니다. 게임의 시스템과 콘텐츠는 Unity와 C#을 활용하여 직접 구현했습니다.

## 2. 개발 환경

- 게임 엔진: Unity 6
- 프로그래밍 언어: C#
- 개발 도구: Visual Studio Code
- 버전 관리: Git, GitHub Desktop
- 개발 플랫폼: Windows
- 빌드 플랫폼: Android (APK)
- 게임 장르: 2D Idle Shooter

## 3. 사용 기술

- Unity(C#)
- 오브젝트 풀링(Object Pooling)
- 데이터 기반 설계(ScriptableObject)
- 세이브 및 로드 시스템
- 이벤트 기반 시스템
- 물리 및 충돌 처리
- 애니메이션 및 UI 구현

## 4. 코어 루프

이 프로젝트는 레퍼런스 게임과 같은 코어 루프로 설계했습니다.

### Core Loop
자동 공격 → 재화 획득 → 능력치 강화 → 무기 업그레이드 → 환생(영구 능력치 강화) → 전투 지속

### Core GamePlay System
### 🔹 Auto Combat System
- 자동으로 소행성을 찾고 공격
- FindTarget -> MoveToTarget -> Attack 상태변화
- 소행성을 파괴하면 재화 획득
- ObjectPooling을 사용하여 소행성, 발사체 생성

### 🔹 Upgrade System
- 소행성을 공격하여 모은 재화로 업그레이드
- ScriptableObject를 통해 기본 수치, 강화 비용 등 별도로 관리

### 🔹 Weapon System
- 재화를 통해 무기 구입
- 무기 종류, 등급 등을 ScriptableObject를 통해 데이터화
- 인벤토리에서 같은 등급의 무기끼리 합성

### 🔹 Stage System
- 소행성 전부 파괴 시 다음 스테이지로 이동
- 플레이어 초기 위치로 이동 및 소행성 재생성

### 🔹 Rebirth System
- 환생을 통해 추가 재화를 획득
- 골드, 무기, 스테이지 초기화 
- 재화를 통해 영구 스탯 증가

### 🔹 Save System
- 모든 재화, 무기, 스탯 등을 Json에 데이터로 저장
- 데이터의 정보들을 로드 

## 5. 게임 진행

게임은 스테이지 기반으로 흘러가며

자동 전투 → 재화 획득 → 업그레이드 및 무기 확장의 구조로 설계되었습니다.

스테이지가 시작되면 중앙을 기준으로 소행성이 생성되며 자동으로 처치합니다.

소행성을 파괴하면 재화가 들어오고 이를 통해 스탯을 강화 할 수 있습니다.

일정 스테이지에 진입하면 환생을 통해 영구 스탯을 강화 할 수 있습니다.

## 6. 기술적 특징

### ✅ ObjectPooling
- 소행성 및 발사체를 ObjectPooling을 통해 생성 및 재사용하여 반복적인 Instantiate와 Destroy 호출을 줄이고, 런타임 성능 부담을 최소화했습니다.

### ✅ ScriptableObject
- ScriptableObject를 활용하여 무기 및 스탯 데이터를 관리하고, 게임 로직과 데이터를 분리하여 새로운 무기와 업그레이드 항목을 쉽게 추가할 수 있도록 구현했습니다.

### ✅ 이벤트 기반 시스템 (Action / Event)
- Action과 이벤트를 활용하여 재화, 스탯, 무기 슬롯 등의 변경 사항을 전달하고 UI를 갱신하도록 구현했습니다.
- 시스템 간 직접적인 참조를 줄여 유지보수성을 높였습니다.

### ✅ 싱글톤 패턴(Singleton Pattern)
- GameManager 등의 전역 관리 객체에 싱글톤 패턴을 적용하여 여러 시스템에서 공통 기능에 접근할 수 있도록 구현했습니다.

## 7. 사용 에셋 출처

- Unity Asset Store(무료 에셋)
- itch.io
- ChatGPT AI를 사용하여 Icon 및 이미지 생성

## 8. 시연 영상

https://youtu.be/i_6GLwH5jcg

## 9. 기술서

https://drive.google.com/file/d/1ErhBrReeaxaE8WXuUXdnkKSfICf0rqGa/view?usp=drive_link
