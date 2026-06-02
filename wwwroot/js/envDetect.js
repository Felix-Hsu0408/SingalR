// 回傳物件描述執行環境
export function detectEnvironment() {
  const ua = navigator.userAgent || '';
  const platform = navigator.platform || '';
  const maxTouch = navigator.maxTouchPoints || 0;

  const isAndroid = /Android/i.test(ua);
  const isIPad = /iPad/i.test(ua) || (platform === 'MacIntel' && maxTouch > 1); // iPadOS
  const isIPhone = /iPhone/i.test(ua);
  const isIOS = isIPhone || isIPad;
  const isWindows = /Win/i.test(platform) || /Windows/i.test(ua);
  const isMac = /Mac/i.test(platform) && !isIOS;
  const isLinux = /Linux/i.test(platform) && !isAndroid;

  const isMobile = isAndroid || isIOS;

  // WebView 偵測（啟發式，非 100% 保證）
  const isIosWebView = isIOS && !/Safari/i.test(ua) && !/CriOS|FxiOS|OPiOS/i.test(ua);
  const isAndroidWebView = isAndroid && (/\bwv\b/i.test(ua) || /Version\/\d+\.\d+/i.test(ua));
  const isWebView = isIosWebView || isAndroidWebView;

  // PWA standalone
  const isStandalone = (window.matchMedia && window.matchMedia('(display-mode: standalone)').matches)
        || window.navigator.standalone === true;

  const { name: browser, version: browserVersion } = detectBrowser(ua);

  return {
    userAgent: ua,
    platform,
    isAndroid,
    isIOS,
    isIPhone,
    isIPad,
    isWindows,
    isMac,
    isLinux,
    isMobile,
    isWebView,
    isIosWebView,
    isAndroidWebView,
    isStandalone,
    browser,
    browserVersion
  };
}

export function detectBrowser(ua) {
    // 順序重要：某些 UA 同時包含多個關鍵字
    let name = 'Unknown', version = '';
    const mEdge = ua.match(/EdgA?\/([\d\.]+)/) || ua.match(/Edg\/([\d\.]+)/);
    const mCriOS = ua.match(/CriOS\/([\d\.]+)/); // Chrome on iOS
    const mChrome = ua.match(/Chrome\/([\d\.]+)/);
    const mSafari = ua.match(/Version\/([\d\.]+).*Safari/);
    const mFirefox = ua.match(/Firefox\/([\d\.]+)/) || ua.match(/FxiOS\/([\d\.]+)/);
    const mOPR = ua.match(/OPR\/([\d\.]+)/);
    const mSamsung = ua.match(/SamsungBrowser\/([\d\.]+)/);
    const mUC = ua.match(/UCBrowser\/([\d\.]+)/);
    const mWeChat = ua.match(/MicroMessenger\/([\d\.]+)/);
    const mQQ = ua.match(/QQBrowser\/([\d\.]+)/);

    if (mEdge) { name = 'Edge'; version = mEdge[1]; }
    else if (mOPR) { name = 'Opera'; version = mOPR[1]; }
    else if (mSamsung) { name = 'SamsungBrowser'; version = mSamsung[1]; }
    else if (mUC) { name = 'UC Browser'; version = mUC[1]; }
    else if (mWeChat) { name = 'WeChat'; version = mWeChat[1]; }
    else if (mQQ) { name = 'QQBrowser'; version = mQQ[1]; }
    else if (mCriOS) { name = 'Chrome (iOS)'; version = mCriOS[1]; }
    else if (mChrome && !/OPR|Edg|SamsungBrowser|UCBrowser/.test(ua)) { name = 'Chrome'; version = mChrome[1]; }
    else if (mFirefox) { name = 'Firefox'; version = mFirefox[1]; }
    else if (mSafari) { name = 'Safari'; version = mSafari[1]; }
    else {
        // Electron / other
        const mElectron = ua.match(/Electron\/([\d\.]+)/);
        if (mElectron) { name = 'Electron'; version = mElectron[1]; }
    }

    return { name, version };
}

// 簡單便利函式：回傳主要 OS 名稱
export function getOSName(env) {
  if (!env) env = detectEnvironment();
  if (env.isIOS) return 'iOS';
  if (env.isAndroid) return 'Android';
  if (env.isWindows) return 'Windows';
  if (env.isMac) return 'macOS';
  if (env.isLinux) return 'Linux';
  return 'Unknown';
}