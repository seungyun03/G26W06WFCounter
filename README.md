# G26W06WFCounter

GUI 프로그래밍 · 20230010 강승윤

참고 PDF: 6주차(1)_Windows_Forms_(.net_core).pdf

PDF의 프로젝트 이름을 저장소와 csproj 이름에 사용했습니다. 파일의 주차 번호와 프로젝트 이름에 포함된 번호가 다를 수 있습니다.

## 실행

Windows와 .NET SDK 10이 필요합니다.

```powershell
dotnet run --project G26W06WFCounter/G26W06WFCounter.csproj
powershell -ExecutionPolicy Bypass -File ./Verify.ps1
```

기존에 검증한 주차별 코드를 독립적으로 빌드할 수 있도록 공통 코드와 필요한 리소스를 함께 옮겼습니다. 연계 수업의 코드도 일부 포함됩니다. 자동 검증은 창을 표시하지 않고 실제 이벤트 처리·바인딩·모델 동작을 검사합니다.
