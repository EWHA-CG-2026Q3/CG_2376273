# Do Not Disturb! 바다 위 한낮의 카바나

> 이화여자대학교 컴퓨터그래픽스 기말 프로젝트 · 2376273 조상은

해변 옆 바다 위 정자에서 즐기는 한낮의 휴식을 담은 휴양지 장면으로, 바다에서 놀다 막 올라와 쉬는 순간을 담았습니다.


## 컨셉
해변 옆 바다 위 정자(카바나)에서 즐기는 한낮의 휴식을 담은 휴양지 장면입니다. 바람에 흔들리는 커튼, 물에 떠 있는 튜브, 흩날리는 꽃잎처럼 계속 움직이는 요소로 한가로운 오후의 분위기를 만들었습니다. 계단에서 침대까지 이어진 젖은 발자국으로, 바다에서 놀다 막 올라와 쉬는 순간이라는 이야기를 담았습니다.
<img width="1440" height="900" alt="스크린샷 2026-12-15 오후 7 03 37" src="https://github.com/user-attachments/assets/06ba8cb2-b50a-4c6e-abef-86e3ea5f9be7" />
<img width="1440" height="900" alt="스크린샷 2026-12-15 오후 7 03 54" src="https://github.com/user-attachments/assets/a75c41fa-85c7-4a54-a6b9-4ccf35c5433b" />



## 사용 기술
Unity 6.3 LTS (6000.3), URP 17.3, C#, HLSL, ProBuilder, Splines, URP Decal Projector, VFX Graph, Volume(포스트프로세싱)

## 대표 기법
- **바람에 흔들리는 베지어 곡면 커튼**: 봉과 밑단 두 베지어 곡선 사이를 격자로 채우고, 밑단 제어점을 sin으로 움직여 바람을 표현했습니다. 커튼 셰이더는 Half Lambert와 빛 투과로 햇빛이 천에 비쳐 보이게 했습니다.
- **행렬로 물 위에 뜬 튜브**: 매 프레임 이동 행렬 T와 회전 행렬 R을 만들어 M = T × R을 정점에 직접 적용했습니다.
- **요구 항목을 차례로 바라보는 투어 카메라**: 스플라인 위의 위치를 코드로 계산하고, 바라볼 물체에 머물렀다가 부드럽게 다음 물체로 넘어갑니다.

## 폴더
- `Assets/Final/`: 기말 장면, 스크립트(Scripts), 셰이더(Shaders), 재질, 프리팹, 텍스처
- `Assets/midproject/`: 중간 프로젝트에서 가져온 접시·비스킷 메시 코드
- `Assets/ThirdParty/`: 외부 에셋

## 외부 에셋
- 정자 모델: (에셋 이름, 링크) — `Assets/ThirdParty/Pavilion`
- 바다 물결 텍스처: (출처) — `Assets/ThirdParty/Textures/Water_Seamless.png`
