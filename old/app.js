/**
 * NelerOluyor — Çekirdek Uygulama Mantığı (app.js)
 *
 * Bu modül hem web sitesi (index.html) hem de
 * tarayıcı eklentisi (popup.html) tarafından kullanılır.
 *
 * Sorumluluklar:
 *  1. URL → SHA-256 hash dönüşümü
 *  2. Supabase veri katmanı (yorumlar + oylar)
 *  3. Kullanıcı arayüzü render fonksiyonları
 */

'use strict';

/* ════════════════════════════════════════════════════
   1. YAPILANDIRMA
   ════════════════════════════════════════════════════ */

const CONFIG = {
  // ─── Supabase Ayarları ───────────────────────────
  // Supabase → Project Settings → API → Project URL
  supabaseUrl: 'https://mjyfmzjqvggyvtjmayro.supabase.co',
  // Supabase → Project Settings → API → anon public key
  supabaseAnonKey: 'sb_publishable_ZN0BNuc17Zrjpm8DvepaUw_60d1MsCj',

  maxCommentLength: 500,
  commentsPerPage: 20,
};

/**
 * Supabase bilgileri gerçekten yapılandırıldı mı?
 * Hâlâ placeholder içeriyorsa → mock modda çalış.
 */
const IS_SUPABASE_CONFIGURED =
  !CONFIG.supabaseUrl.includes('PROJE_ID') &&
  !CONFIG.supabaseAnonKey.includes('BURAYA');

CONFIG.useMock = !IS_SUPABASE_CONFIGURED;

/* ════════════════════════════════════════════════════
   2. SUPABASE İSTEMCİSİ
   Harici CDN bağımlılığı olmadan saf fetch ile REST API
   ════════════════════════════════════════════════════ */

/**
 * Supabase REST API'sine istek atar.
 * @param {string} endpoint — örn: '/rest/v1/comments'
 * @param {RequestInit} options
 * @returns {Promise<any>}
 */
async function supabaseFetch(endpoint, options = {}) {
  const url = `${CONFIG.supabaseUrl}${endpoint}`;
  const headers = {
    'apikey': CONFIG.supabaseAnonKey,
    'Authorization': `Bearer ${CONFIG.supabaseAnonKey}`,
    'Content-Type': 'application/json',
    'Prefer': 'return=representation',
    ...(options.headers ?? {}),
  };

  const res = await fetch(url, { ...options, headers });

  if (!res.ok) {
    const err = await res.json().catch(() => ({}));
    throw new Error(err.message ?? `Supabase hatası: ${res.status}`);
  }

  // 204 No Content
  if (res.status === 204) return null;
  return res.json();
}

/**
 * Supabase RPC (stored procedure) çağrısı.
 * Oylama için cast_vote fonksiyonunu çağırır.
 * @param {string} fn — fonksiyon adı
 * @param {Object} params
 */
async function supabaseRpc(fn, params = {}) {
  return supabaseFetch(`/rest/v1/rpc/${fn}`, {
    method: 'POST',
    body: JSON.stringify(params),
  });
}

/* ════════════════════════════════════════════════════
   2. URL HASHING — SHA-256 ile Gizlilik
   Web Crypto API kullanılır (tarayıcı ve eklenti uyumlu)
   ════════════════════════════════════════════════════ */

/**
 * Verilen URL'yi normalize eder:
 * - Protokolü kaldırır (https://, http://)
 * - Sondaki slash'ı kaldırır
 * - Küçük harfe çevirir
 * @param {string} rawUrl
 * @returns {string} normalize edilmiş URL
 */
export function normalizeUrl(rawUrl) {
  let url = rawUrl.trim().toLowerCase();
  // Protokolü sil
  url = url.replace(/^https?:\/\//, '');
  // Sondaki slash kaldır
  url = url.replace(/\/$/, '');
  return url;
}

/**
 * URL'yi SHA-256 ile hash'ler.
 * Veritabanında raw URL yerine hash saklanır → gizlilik + performans.
 * @param {string} url — normalize edilmiş veya ham URL
 * @returns {Promise<string>} hex formatında SHA-256 hash
 */
export async function hashUrl(url) {
  const normalized = normalizeUrl(url);
  const encoded = new TextEncoder().encode(normalized);
  const hashBuffer = await crypto.subtle.digest('SHA-256', encoded);
  const hashArray = Array.from(new Uint8Array(hashBuffer));
  const hashHex = hashArray.map(b => b.toString(16).padStart(2, '0')).join('');
  return hashHex;
}

/* ════════════════════════════════════════════════════
   3. RENK PALETİ & YARDIMCILAR
   ════════════════════════════════════════════════════ */

/** Avatar renk paleti */
const AVATAR_COLORS = [
  '#6c8dfa', '#a78bfa', '#34d399', '#fbbf24',
  '#f87171', '#38bdf8', '#fb7185', '#a3e635',
];

/* ════════════════════════════════════════════════════
   Reddit-tarzı Kullanıcı Adı Üreteci
   Format: Sıfat + İsim + Salt(4 hex)
   Örnek: GizliTilki_a3f2, KozmikPanda_91cb
   Salt = timestamp + random -> SHA-256'nın ilk 4 hex karakteri
   ════════════════════════════════════════════════════ */

const USERNAME_ADJECTIVES = [
  'Gizli', 'Sessiz', 'Kozmik', 'Dijital', 'Kristal',
  'Neon', 'Elektrik', 'Bulut', 'Yıldız', 'Gölge',
  'Arktik', 'Solar', 'Kuantum', 'Siber', 'Astral',
  'Kaotik', 'Anonim', 'Fantom', 'Galaksi', 'Lazer',
  'Mitik', 'Pasifik', 'Retro', 'Stealth', 'Turbo',
  'Ultra', 'Vorteks', 'Xenon', 'Zen', 'Omega',
];

const USERNAME_NOUNS = [
  'Tilki', 'Panda', 'Kurt', 'Kartal', 'Baykus',
  'Kaplan', 'Yunus', 'Karga', 'Samur', 'Fener',
  'Pusla', 'Kale', 'Atlas', 'Prizma', 'Radar',
  'Motor', 'Pilot', 'Roket', 'Dalga', 'Volkan',
  'Viking', 'Ninja', 'Ejder', 'Golem', 'Titan',
  'Patron', 'Korsan', 'Gezgin', 'Savaşçı', 'Kahin',
];

/**
 * Reddit-tarzı benzersiz kullanıcı adı (isim kısmı) üretir.
 * @returns {string} Örn: "KozmikTilki"
 */
export function generateUsername() {
  const adj = USERNAME_ADJECTIVES[Math.floor(Math.random() * USERNAME_ADJECTIVES.length)];
  const noun = USERNAME_NOUNS[Math.floor(Math.random() * USERNAME_NOUNS.length)];
  return `${adj}${noun}`;
}

/**
 * Kullanıcı adının benzersizliğini sağlamak için 6 haneli rastgele harf/sayı (salt) üretir.
 * @returns {string} Örn: "a1b2c3"
 */
export function generateSalt() {
  const chars = 'abcdefghijklmnopqrstuvwxyz0123456789';
  let salt = '';
  for (let i = 0; i < 6; i++) {
    salt += chars.charAt(Math.floor(Math.random() * chars.length));
  }
  return salt;
}

/**
 * Tarayıcı oturumu için benzersiz ID üretir veya döndürür.
 * @returns {string}
 */
export function getSessionId() {
  if (typeof localStorage === 'undefined') return 'bg-session'; // Service Worker ortamı
  const KEY = 'neleroluyor_session_id';
  let id = localStorage.getItem(KEY);
  if (!id) {
    id = crypto.randomUUID?.() ??
      Math.random().toString(36).slice(2) + Date.now().toString(36);
    localStorage.setItem(KEY, id);
  }
  return id;
}

/** Mock veri */
const MOCK_DB = [
  {
    id: 'c1', url_hash: 'default', author: 'SessizKurt_4f2a',
    avatar_color: AVATAR_COLORS[0],
    text: 'Bu sayfa gerçekten çok bilgilendirici. İçerik kalitesi yüksek, tasarım sade ama etkileyici.',
    created_at: new Date(Date.now() - 3600_000 * 2).toISOString(), likes: 12, dislikes: 1,
  },
  {
    id: 'c2', url_hash: 'default', author: 'KozmikPanda_91cb',
    avatar_color: AVATAR_COLORS[1],
    text: 'Aynı fikri ben de araştırıyordum. Yorumlar bölümü olmadan eksikti, artık tamamlandı 👍',
    created_at: new Date(Date.now() - 3600_000 * 5).toISOString(), likes: 8, dislikes: 0,
  },
  {
    id: 'c3', url_hash: 'default', author: 'NeonBaykus_e7d3',
    avatar_color: AVATAR_COLORS[2],
    text: 'Sayfa yüklenme hızı biraz yavaş ama içerik değerli. Mobilde de gayet iyi görünüyor.',
    created_at: new Date(Date.now() - 3600_000 * 24).toISOString(), likes: 5, dislikes: 2,
  },
];

/* ════════════════════════════════════════════════════
   4. VERİ ERİŞİM KATMANI — Supabase REST
   ════════════════════════════════════════════════════ */

/**
 * Supabase sütun adlarını (snake_case) UI'ye uygun
 * camelCase formatına dönüştürür.
 * @param {Object} row — Supabase'den gelen ham satır
 * @returns {Object} normalize yorum nesnesi
 */
function normalizeComment(row) {
  return {
    id: row.id,
    urlHash: row.url_hash,
    author: row.author,
    avatarColor: row.avatar_color,
    text: row.text,
    createdAt: row.created_at,
    likes: row.likes ?? 0,
    dislikes: row.dislikes ?? 0,
    laughs: row.laughs ?? 0,
    loves: row.loves ?? 0,
  };
}

/**
 * Verilen URL'nin yorumlarını getirir.
 * CONFIG.useMock = true → mock veri
 * CONFIG.useMock = false → Supabase
 * @param {string} url
 * @returns {Promise<{hash: string, comments: Array, total: number}>}
 */
export async function fetchComments(url) {
  const hash = await hashUrl(url);

  if (CONFIG.useMock) {
    await delay(600);
    const comments = MOCK_DB.map(normalizeComment);
    return { hash, comments, total: comments.length };
  }

  // Supabase: url_hash'e göre filtrele, en yeniden eskiye sırala
  const rows = await supabaseFetch(
    `/rest/v1/comments?url_hash=eq.${hash}&is_hidden=eq.false&order=created_at.desc&limit=${CONFIG.commentsPerPage}`
  );

  const comments = (rows ?? []).map(normalizeComment);
  return { hash, comments, total: comments.length };
}

/**
 * Yeni bir yorum kaydeder.
 * @param {string} url — yorum yapılacak URL
 * @param {string} text — yorum metni
 * @param {string} [author] — kullanıcı adı (boşsa otomatik üretilir)
 * @returns {Promise<Object>} oluşturulan yorum nesnesi
 */
export async function submitComment(url, text, author) {
  if (!text || text.trim().length < 3) {
    throw new Error('Yorum en az 3 karakter olmalıdır.');
  }
  if (text.length > CONFIG.maxCommentLength) {
    throw new Error(`Yorum en fazla ${CONFIG.maxCommentLength} karakter olabilir.`);
  }

  const hash = await hashUrl(url);

  // Kullanıcı adı boşsa Reddit-tarzı üret
  if (!author || !author.trim()) {
    author = await generateUsername();
  } else {
    author = author.trim();
  }

  const avatarColor = AVATAR_COLORS[Math.floor(Math.random() * AVATAR_COLORS.length)];

  if (CONFIG.useMock) {
    await delay(400);
    const newComment = normalizeComment({
      id: `c_${Date.now()}`, url_hash: hash, author,
      avatar_color: avatarColor, text: text.trim(),
      created_at: new Date().toISOString(), likes: 0, dislikes: 0,
    });
    MOCK_DB.unshift({ ...newComment, url_hash: hash, avatar_color: avatarColor, created_at: newComment.createdAt });
    return newComment;
  }

  // Supabase INSERT
  const rows = await supabaseFetch('/rest/v1/comments', {
    method: 'POST',
    body: JSON.stringify({
      url_hash: hash,
      author: author,
      avatar_color: avatarColor,
      text: text.trim(),
    }),
  });

  return normalizeComment(Array.isArray(rows) ? rows[0] : rows);
}

/**
 * Bir yorumu beğen veya beğenme.
 * Supabase'de cast_vote() stored procedure'ü çağrılır.
 * @param {string} commentId
 * @param {'like'|'dislike'} type
 * @returns {Promise<void>}
 */
export async function voteComment(commentId, type) {
  if (CONFIG.useMock) {
    await delay(150);
    return;
  }

  // cast_vote() fonksiyonu çift oyu ve geri almayı otomatik yönetir
  const res = await supabaseRpc('cast_vote', {
    p_comment_id: commentId,
    p_session_id: getSessionId(),
    p_vote_type: type,
  });

  return normalizeComment(res);
}

/* ════════════════════════════════════════════════════
   5. RENDER / UI YARDIMCILARI
   ════════════════════════════════════════════════════ */

/**
 * Zaman damgasını kullanıcı dostu bir formata çevirir.
 * @param {string} isoDate
 * @returns {string}
 */
export function formatTime(isoDate) {
  const diff = Date.now() - new Date(isoDate).getTime();
  const mins = Math.floor(diff / 60_000);
  const hours = Math.floor(diff / 3_600_000);
  const days = Math.floor(diff / 86_400_000);

  if (mins < 1) return 'az önce';
  if (mins < 60) return `${mins} dk önce`;
  if (hours < 24) return `${hours} sa önce`;
  if (days < 7) return `${days} gün önce`;
  return new Date(isoDate).toLocaleDateString('tr-TR');
}

/**
 * Yazar adının baş harflerini avatar olarak kullanır.
 * @param {string} username
 * @returns {string}
 */
export function getInitials(username) {
  return username.substring(0, 2).toUpperCase();
}

/**
 * Tek bir yorum kartı HTML'i üretir.
 * @param {Object} comment
 * @returns {string} HTML string
 */
export function renderCommentCard(comment) {
  const initials = getInitials(comment.author);
  const time = formatTime(comment.createdAt);

  return `
    <article class="comment-card animate-fadeIn" data-id="${comment.id}">
      <div class="comment-header">
        <div class="comment-author">
          <div class="avatar" style="background:${comment.avatarColor}22; color:${comment.avatarColor}; border: 1px solid ${comment.avatarColor}44;">
            ${initials}
          </div>
          <span class="comment-username">${escapeHtml(comment.author)}</span>
        </div>
        <span class="comment-time">${time}</span>
      </div>
      <p class="comment-body">${escapeHtml(comment.text)}</p>
      <div class="comment-actions">
        <button class="action-btn" data-action="vote" data-type="like" data-id="${comment.id}" title="Beğen">
          👍 <span class="vote-count">${comment.likes}</span>
        </button>
        <button class="action-btn" data-action="vote" data-type="laugh" data-id="${comment.id}" title="Güldüm">
          😂 <span class="vote-count">${comment.laughs || 0}</span>
        </button>
        <button class="action-btn" data-action="vote" data-type="love" data-id="${comment.id}" title="Harika">
          ❤️ <span class="vote-count">${comment.loves || 0}</span>
        </button>
        <button class="action-btn" data-action="vote" data-type="dislike" data-id="${comment.id}" title="Beğenme">
          👎 <span class="vote-count">${comment.dislikes}</span>
        </button>
        <button class="action-btn" data-action="report" data-id="${comment.id}" title="Bildir" style="margin-left:auto; opacity:0.7;">
          🚩
        </button>
      </div>
    </article>
  `;
}

/**
 * Yorum listesini bir container içine render eder.
 * @param {Array} comments
 * @param {HTMLElement} container
 */
export function renderCommentList(comments, container) {
  const parser = new DOMParser();

  if (!comments || comments.length === 0) {
    const doc = parser.parseFromString(`
      <div class="empty-state">
        <div class="empty-state-icon">💬</div>
        <div class="empty-state-title">Henüz yorum yok</div>
        <div class="empty-state-desc">Bu URL için ilk yorumu sen yap!</div>
      </div>
    `, 'text/html');
    container.replaceChildren(...doc.body.childNodes);
    return;
  }

  const doc = parser.parseFromString(comments.map(renderCommentCard).join(''), 'text/html');
  container.replaceChildren(...doc.body.childNodes);
}

/**
 * XSS koruması — HTML karakterlerini escape eder.
 * @param {string} str
 * @returns {string}
 */
export function escapeHtml(str) {
  if (!str) return '';
  return str.replace(/[&<>"']/g, function (m) {
    return {
      '&': '&amp;',
      '<': '&lt;',
      '>': '&gt;',
      '"': '&quot;',
      "'": '&#39;'
    }[m];
  });
}

/**
 * Toast bildirimi göster.
 * @param {string} message
 * @param {'success'|'error'|'info'} type
 */
export function showToast(message, type = 'info') {
  const icons = { success: '✅', error: '❌', info: 'ℹ️' };
  const toast = document.createElement('div');
  toast.className = `toast ${type}`;
  const spanIcon = document.createElement('span');
  spanIcon.textContent = icons[type];
  const spanText = document.createElement('span');
  spanText.textContent = message;
  
  toast.appendChild(spanIcon);
  toast.appendChild(spanText);
  document.body.appendChild(toast);
  setTimeout(() => toast.remove(), 3500);
}

/* ════════════════════════════════════════════════════
   6. OLAY YÖNETİCİLERİ (Global yerine Export)
   ════════════════════════════════════════════════════ */

export async function handleVoteEvent(commentId, type, btn) {
  // Aşırı tıklamayı engelle
  if (btn.dataset.loading) return;
  btn.dataset.loading = '1';

  try {
    const updatedComment = await voteComment(commentId, type);

    // Yorumun bulunduğu HTML kartını bul ve içindeki 4 butonun sayacını güncelle
    const actionsDiv = btn.closest('.comment-actions');
    if (actionsDiv && updatedComment) {
      const likeSpan = actionsDiv.querySelector('[data-type="like"] .vote-count');
      const laughSpan = actionsDiv.querySelector('[data-type="laugh"] .vote-count');
      const loveSpan = actionsDiv.querySelector('[data-type="love"] .vote-count');
      const dislikeSpan = actionsDiv.querySelector('[data-type="dislike"] .vote-count');

      if (likeSpan) likeSpan.textContent = updatedComment.likes;
      if (laughSpan) laughSpan.textContent = updatedComment.laughs;
      if (loveSpan) loveSpan.textContent = updatedComment.loves;
      if (dislikeSpan) dislikeSpan.textContent = updatedComment.dislikes;

      // Kullanıcının yeni tıkladığı butonu aydınlat, diğerlerini söndür
      actionsDiv.querySelectorAll('.action-btn').forEach(b => b.classList.remove('active'));
      // Eğer sayı arttıysa (geri alma durumu değilse) aktif yapabiliriz, 
      // ama basitçe son tıklananı aktif bırakmak yeterli.
      btn.classList.add('active');
    }
  } catch (e) {
    console.warn('Oy gönderilemedi:', e);
    showToast('Oylama sırasında hata oluştu.', 'error');
  } finally {
    delete btn.dataset.loading;
  }
}

export async function handleReportEvent(commentId) {
  try {
    await supabaseRpc('report_comment', { p_comment_id: commentId });
    showToast('Bildiriminiz alındı. İncelenecektir!', 'success');
  } catch (e) {
    showToast('Bildirim gönderilemedi.', 'error');
  }
}

/* ════════════════════════════════════════════════════
   7. YARDIMCI FONKSİYONLAR
   ════════════════════════════════════════════════════ */

/** Promise tabanlı gecikme */
function delay(ms) {
  return new Promise(resolve => setTimeout(resolve, ms));
}

/**
 * Verilen string'in geçerli bir URL olup olmadığını kontrol eder.
 * @param {string} str
 * @returns {boolean}
 */
export function isValidUrl(str) {
  try {
    const url = new URL(str.startsWith('http') ? str : `https://${str}`);
    return url.hostname.includes('.');
  } catch {
    return false;
  }
}
