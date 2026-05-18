/**
 * NelerOluyor Eklenti — Arka Plan Scripti (background.js)
 */

// Supabase URL ve Key (app.js'den buraya da yansıtılmalıdır)
// Eğer sistem mock moddaysa rozet gösterimi pasif olur.
const SUPABASE_URL = 'https://mjyfmzjqvggyvtjmayro.supabase.co';
const SUPABASE_KEY = 'sb_publishable_ZN0BNuc17Zrjpm8DvepaUw_60d1MsCj';

// Rozet rengi
chrome.action.setBadgeBackgroundColor({ color: '#e100ff' });

async function hashUrl(url) {
  if (!url) return '';
  const encoder = new TextEncoder();
  const data = encoder.encode(url);
  const hashBuffer = await crypto.subtle.digest('SHA-256', data);
  const hashArray = Array.from(new Uint8Array(hashBuffer));
  return hashArray.map(b => b.toString(16).padStart(2, '0')).join('');
}

async function updateBadge(tabId, url) {
  if (!url || !url.startsWith('http')) {
    chrome.action.setBadgeText({ text: '', tabId });
    return;
  }

  if (SUPABASE_URL.includes('PROJE_ID')) {
    // Kurulum henüz yapılmadıysa rozeti kapat
    chrome.action.setBadgeText({ text: '', tabId });
    return;
  }

  try {
    const hash = await hashUrl(url);
    const api = `${SUPABASE_URL}/rest/v1/comments?url_hash=eq.${hash}&is_hidden=eq.false&select=id`;

    const response = await fetch(api, {
      headers: {
        'apikey': SUPABASE_KEY,
        'Authorization': `Bearer ${SUPABASE_KEY}`
      }
    });

    if (response.ok) {
      const data = await response.json();
      const count = data.length || 0;
      const text = count > 0 ? (count > 99 ? '99+' : count.toString()) : '';
      chrome.action.setBadgeText({ text, tabId });
    }
  } catch (err) {
    chrome.action.setBadgeText({ text: '', tabId });
  }
}

// Sayfa yüklendiğinde rozeti güncelle
chrome.tabs.onUpdated.addListener((tabId, changeInfo, tab) => {
  if (changeInfo.status === 'complete' && tab.url) {
    updateBadge(tabId, tab.url);
  }
});

// Sekme geçişlerinde rozeti güncelle
chrome.tabs.onActivated.addListener(async (activeInfo) => {
  try {
    const tab = await chrome.tabs.get(activeInfo.tabId);
    if (tab.url) {
      updateBadge(tab.tabId, tab.url);
    }
  } catch (e) { /* ignore */ }
});

chrome.runtime.onMessage.addListener(function (message, sender, sendResponse) {
  if (message.action === 'getActiveTabUrl') {
    chrome.tabs.query({ active: true, currentWindow: true }, function (tabs) {
      var url = (tabs[0] && tabs[0].url) ? tabs[0].url : '';
      sendResponse({ url: url });
    });
    return true;
  }
});
