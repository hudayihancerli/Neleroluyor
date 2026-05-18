/**
 * NelerOluyor Eklenti — Popup Mantığı (extension.js)
 *
 * Popup açıldığında:
 *  1. Aktif sekmenin URL'sini al
 *  2. app.js üzerinden yorumları getir
 *  3. Yorum yazma / gönderme / oylama
 */

'use strict';

import {
  fetchComments,
  submitComment,
  renderCommentList,
  renderCommentCard,
  showToast,
  hashUrl,
  normalizeUrl,
  isValidUrl,
  generateUsername,
  generateSalt,
  handleVoteEvent,
  handleReportEvent,
} from './app.js';

/* ═══════════════════════════════════
   DURUM
   ═══════════════════════════════════ */
let currentUrl = '';
let currentHash = '';
let isLoading = false;
let CURRENT_COMMENTS = [];

/* ═══════════════════════════════════
   DOM
   ═══════════════════════════════════ */
const $ = (id) => document.getElementById(id);

const view = {
  loading: $('view-loading'),
  error: $('view-error'),
  main: $('view-main'),
};

const el = {
  urlDisplay: $('popup-url-display'),
  urlHash: $('popup-url-hash'),
  favicon: $('popup-favicon'),
  comments: $('popup-comments-list'),
  count: $('popup-comments-count'),
  textarea: $('popup-textarea'),
  charCount: $('popup-char-count'),
  username: $('popup-username'),
  salt: $('popup-salt'),
  btnRandomize: $('popup-btn-randomize'),
  btnSubmit: $('popup-btn-submit'),
  btnBrand: $('popup-btn-brand'),
  btnRefresh: $('popup-btn-refresh'),
  errorMsg: $('popup-error-msg'),
  btnRetry: $('popup-btn-retry'),
  sortSelect: $('popup-sort-select'),
};

/* ═══════════════════════════════════
   GÖRÜNÜM YÖNETİMİ
   ═══════════════════════════════════ */
function showView(name) {
  Object.entries(view).forEach(([key, node]) => {
    node.hidden = key !== name;
  });
}

/* ═══════════════════════════════════
   AKTİF SEKME URL'Sİ
   ═══════════════════════════════════ */
async function getActiveTabUrl() {
  return new Promise((resolve) => {
    chrome.tabs.query({ active: true, currentWindow: true }, (tabs) => {
      const tab = tabs[0];
      if (!tab?.url || !tab.url.startsWith('http')) {
        resolve('');
      } else {
        resolve(tab.url);
      }
    });
  });
}

/* ═══════════════════════════════════
   YORUMLARI YÜKLE
   ═══════════════════════════════════ */
async function loadComments(url) {
  if (!url || isLoading) return;
  isLoading = true;
  currentUrl = url;

  showView('loading');

  try {
    currentHash = await hashUrl(url);

    // URL bilgisini göster
    el.urlDisplay.textContent = normalizeUrl(url);
    el.urlDisplay.title = url;

    // Hash kısaltma
    el.urlHash.textContent = currentHash.substring(0, 12) + '…';
    el.urlHash.title = `SHA-256: ${currentHash}`;

    // Favicon
    const domain = new URL(url).hostname;
    el.favicon.src = `https://www.google.com/s2/favicons?domain=${domain}&sz=32`;
    el.favicon.onerror = () => { el.favicon.style.display = 'none'; };

    // Yorumları çek
    const { comments } = await fetchComments(url);
    CURRENT_COMMENTS = comments;

    showView('main');

    el.count.textContent = comments.length;
    renderSortedComments();

  } catch (err) {
    console.error('[NelerOluyor] Yükleme hatası:', err);
    el.errorMsg.textContent = err.message || 'Yorumlar yüklenemedi.';
    showView('error');
  } finally {
    isLoading = false;
  }
}

/* ═══════════════════════════════════
   YORUM GÖNDER
   ═══════════════════════════════════ */
const SUBMIT_LABEL = el.btnSubmit.textContent;

async function handleSubmit() {
  const text = el.textarea.value.trim();

  if (!text || text.length < 3) {
    showToast('Yorum en az 3 karakter olmalı.', 'error');
    return;
  }
  if (!currentUrl) {
    showToast('URL bulunamadı.', 'error');
    return;
  }

  // Buton → yükleniyor
  el.btnSubmit.disabled = true;
  el.btnSubmit.textContent = '';
  const spinner = document.createElement('span');
  spinner.className = 'btn-spinner';
  el.btnSubmit.appendChild(spinner);

  try {
    const uName = el.username.value.trim() || 'Anonim';
    const uSalt = el.salt.value.trim() || generateSalt();
    const authorStr = `${uName}_${uSalt}`; // "#" yerine "_" kullanılıyor

    // Kullanıcı adını ve salt değerini sonraki açılışlar için kaydet
    localStorage.setItem('neleroluyor_saved_username', uName);
    localStorage.setItem('neleroluyor_saved_salt', uSalt);

    const newComment = await submitComment(currentUrl, text, authorStr);

    // Gelen yorumu mevcut listeye ekle ve yeniden sıralayıp çiz
    CURRENT_COMMENTS.push(newComment);
    renderSortedComments();

    // Formu sıfırla
    el.textarea.value = '';
    updateCharCount();

    // Sayaç
    el.count.textContent = parseInt(el.count.textContent || '0') + 1;

    showToast('Yorumunuz paylaşıldı! 🎉', 'success');
  } catch (err) {
    showToast(err.message, 'error');
  } finally {
    el.btnSubmit.disabled = false;
    el.btnSubmit.textContent = SUBMIT_LABEL;
  }
}

/* ═══════════════════════════════════
   SIRALAMA SİSTEMİ
   ═══════════════════════════════════ */
function renderSortedComments() {
  const type = el.sortSelect.value;
  let sorted = [...CURRENT_COMMENTS];

  if (type === 'popular') {
    // Etkileşim puanına göre (Beğeni - Dislike) azalan sırada.
    sorted.sort((a, b) => {
      const scoreA = (a.likes || 0) - (a.dislikes || 0);
      const scoreB = (b.likes || 0) - (b.dislikes || 0);
      if (scoreB !== scoreA) return scoreB - scoreA;
      return new Date(b.createdAt) - new Date(a.createdAt);
    });
  } else {
    // newest (Tarihe göre yeni en üstte)
    sorted.sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt));
  }

  renderCommentList(sorted, el.comments);
}

/* ═══════════════════════════════════
   KARAKTER SAYACI
   ═══════════════════════════════════ */
function updateCharCount() {
  const len = el.textarea.value.length;
  el.charCount.textContent = len;
  const small = document.createElement('small');
  small.textContent = '/500';
  el.charCount.appendChild(small);

  el.charCount.classList.remove('warn', 'danger');
  if (len > 450) el.charCount.classList.add('danger');
  else if (len > 375) el.charCount.classList.add('warn');
}

/* ═══════════════════════════════════
   OLAY DİNLEYİCİLERİ
   ═══════════════════════════════════ */

// Gönder
el.btnSubmit.addEventListener('click', handleSubmit);

// Ctrl+Enter
el.textarea.addEventListener('keydown', (e) => {
  if ((e.ctrlKey || e.metaKey) && e.key === 'Enter') handleSubmit();
});

// Karakter sayacı
el.textarea.addEventListener('input', updateCharCount);

// Logo'ya tıklayınca GitHub'a git
el.btnBrand.addEventListener('click', (e) => {
  e.preventDefault();
  chrome.tabs.create({ url: 'https://github.com/hudayihancerli' }); // Kendi github profil linkini buraya yazabilirsin
});

// Yenile
el.btnRefresh.addEventListener('click', () => {
  if (currentUrl) loadComments(currentUrl);
});

// Tekrar dene
el.btnRetry.addEventListener('click', () => {
  if (currentUrl) loadComments(currentUrl);
});

// Sıralama Değişimi
el.sortSelect.addEventListener('change', renderSortedComments);

// Oylama ve Bildirme (Event Delegation)
el.comments.addEventListener('click', (e) => {
  const btn = e.target.closest('.action-btn');
  if (!btn) return;

  const action = btn.dataset.action;
  const id = btn.dataset.id;

  if (action === 'vote') {
    const type = btn.dataset.type;
    handleVoteEvent(id, type, btn);
  } else if (action === 'report') {
    handleReportEvent(id);
  }
});

/* ═══════════════════════════════════
   BAŞLATMA
   ═══════════════════════════════════ */
(async () => {
  // İlk açılışta localStorage'da kayıtlı isim varsa onu getir, yoksa rastgele üret
  try {
    const savedName = localStorage.getItem('neleroluyor_saved_username');
    const savedSalt = localStorage.getItem('neleroluyor_saved_salt');

    el.username.value = savedName || generateUsername();
    el.salt.value = savedSalt || generateSalt();
  } catch { /* ignore */ }

  const url = await getActiveTabUrl();

  if (!url) {
    el.errorMsg.textContent = 'Bu sayfa desteklenmiyor. Lütfen bir web sitesini ziyaret edin.';
    showView('error');
    el.btnRetry.style.display = 'none';
    return;
  }

  await loadComments(url);
})();

// Rastgele isim butonu
el.btnRandomize.addEventListener('click', () => {
  const newName = generateUsername();
  el.username.value = newName;

  // Salt'ı değiştirmeyip sadece yeni ismi kaydet
  localStorage.setItem('neleroluyor_saved_username', newName);
  el.username.focus();
});
