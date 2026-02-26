# Appium LambdaTest Sample

C# NUnit Appium tests running on real Android and iOS devices via LambdaTest cloud.
Includes both **mobile browser tests** (Todo App) and **native app tests** (Proverbial App).

## Prerequisites

- .NET 6.0 SDK or later
- LambdaTest account (set environment variables)

## Setup

Set your LambdaTest credentials as environment variables:

```bash
export LT_USERNAME="your_username"
export LT_ACCESS_KEY="your_access_key"
```

## Install Dependencies

```bash
dotnet restore
```

## Run Tests

Run all tests (browser + native app, parallel):
```bash
dotnet test
```

### Browser Tests Only (Todo App)
```bash
dotnet test --filter "FullyQualifiedName~TodoApp"
```

### Native App Tests Only (Proverbial App)
```bash
dotnet test --filter "FullyQualifiedName~NativeApp"
```

### Single Device Tests Only
```bash
dotnet test --filter "FullyQualifiedName~Single"
```

### Android Single Test Only
```bash
dotnet test --filter "FullyQualifiedName~AndroidSingleTest"
```

### iOS Single Test Only
```bash
dotnet test --filter "FullyQualifiedName~IosSingleTest"
```

### Android Parallel Tests
```bash
dotnet test --filter "FullyQualifiedName~AndroidParallelTest"
```

### iOS Parallel Tests
```bash
dotnet test --filter "FullyQualifiedName~IosParallelTest"
```

## Test Matrix

### Mobile Browser Tests (Todo App)

| Platform | Device     | Version | Browser |
|----------|-----------|---------|---------|
| Android  | Galaxy S23 | 13.0    | Chrome  |
| Android  | Pixel 7    | 13.0    | Chrome  |
| iOS      | iPhone 14  | 16      | Safari  |
| iOS      | iPhone 13  | 15      | Safari  |

### Native App Tests (Proverbial App)

| Platform | Device     | Version | App                      |
|----------|-----------|---------|--------------------------|
| Android  | Galaxy S23 | 13.0    | lt://proverbial-android  |
| Android  | Pixel 7    | 13.0    | lt://proverbial-android  |
| iOS      | iPhone 14  | 16      | lt://proverbial-ios      |
| iOS      | iPhone 13  | 15      | lt://proverbial-ios      |

## Project Structure

```
Appium-LambdaTest-Sample/
├── LambdaTestAppiumDriver.cs        # Driver init for both browser & native app modes
├── TodoAppTests.cs                  # Parallel browser tests across 4 devices
├── TodoAppSingleTests.cs            # Single device browser test
├── NativeApp/
│   ├── AndroidParallelTest.cs       # Android native app tests (8 tests x 2 devices)
│   ├── IosParallelTest.cs           # iOS native app tests (8 tests x 2 devices)
│   ├── AndroidSingleTest.cs         # Single device Android native app test
│   └── IosSingleTest.cs             # Single device iOS native app test
├── Appium-LambdaTest-Sample.csproj
└── Appium-LambdaTest-Sample.sln
```

## Native App Test Cases

Each device runs these 8 tests against the Proverbial app:

| # | Test                   | What it does                                       |
|---|------------------------|----------------------------------------------------|
| 1 | ChangeColorTest        | Taps color button to toggle background color       |
| 2 | TextDisplayTest        | Taps text button and verifies text element          |
| 3 | ToastTest              | Triggers a toast message                            |
| 4 | NotificationTest       | Triggers a push notification                        |
| 5 | GeoLocationTest        | Opens geolocation screen and navigates back         |
| 6 | SpeedTestNavigation    | Opens speed test screen and navigates back          |
| 7 | BrowserNavigationTest  | Opens in-app browser, navigates to lambdatest.com   |
| 8 | FullFlowTest           | End-to-end: Color -> Text -> Toast -> Notification  |

## Using Your Own App

Replace the `APP_URL` constant with your uploaded app URL:

```csharp
// Upload your APK/IPA to LambdaTest first, then use the returned URL
private const string APP_URL = "lt://APP10160161171234567890";
```

Upload via curl:
```bash
curl -u "$LT_USERNAME:$LT_ACCESS_KEY" \
  -X POST "https://manual-api.lambdatest.com/app/upload/realDevice" \
  -F "appFile=@/path/to/your/app.apk" \
  -F "name=MyApp"
```
