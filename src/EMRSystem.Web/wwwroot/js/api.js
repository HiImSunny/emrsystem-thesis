// API utility functions with JWT token handling

const API = {
  baseUrl: '/api',

  // Get JWT token from localStorage
  getToken() {
    return localStorage.getItem('accessToken');
  },

  // Set JWT token
  setToken(token) {
    localStorage.setItem('accessToken', token);
  },

  // Remove JWT token
  removeToken() {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');
  },

  // Build headers with JWT
  getHeaders() {
    const headers = {
      'Content-Type': 'application/json'
    };

    const token = this.getToken();
    if (token) {
      headers['Authorization'] = `Bearer ${token}`;
    }

    return headers;
  },

  // Generic fetch wrapper
  async request(endpoint, options = {}) {
    const url = `${this.baseUrl}${endpoint}`;
    const config = {
      ...options,
      headers: {
        ...this.getHeaders(),
        ...options.headers
      }
    };

    try {
      const response = await fetch(url, config);
      const data = await this.parseResponseBody(response);

      if (!response.ok) {
        const buildError = (message) => {
          const error = new Error(message);
          error.status = response.status;
          error.endpoint = endpoint;
          return error;
        };

        // Handle 401 Unauthorized
        if (response.status === 401) {
          this.removeToken();
          window.location.href = '/login';
          throw buildError('Session expired. Please login again.');
        }

        if (response.status === 503) {
          const maintenanceReason = typeof data === 'object' && data?.error?.details
            ? data.error.details
            : 'System maintenance in progress.';
          window.location.href = '/maintenance';
          throw buildError(maintenanceReason);
        }

        // Handle API error response
        if (typeof data === 'object' && data?.error) {
          throw buildError(data.error.details || 'An error occurred');
        }

        if (typeof data === 'object' && data?.message) {
          throw buildError(data.message);
        }

        if (typeof data === 'string' && data) {
          throw buildError(data);
        }

        throw buildError(`Request failed (${response.status})`);
      }

      if (data === null) {
        return {
          success: true,
          data: null
        };
      }

      if (typeof data === 'string') {
        return {
          success: true,
          data
        };
      }

      return data;
    } catch (error) {
      if (!options.suppressErrorLogging) {
        console.error('API Error:', error);
      }
      throw error;
    }
  },

  async parseResponseBody(response) {
    if (response.status === 204 || response.status === 205) {
      return null;
    }

    const raw = await response.text();
    if (!raw) {
      return null;
    }

    const trimmed = raw.trim();
    if (!trimmed) {
      return null;
    }

    const contentType = response.headers.get('content-type') || '';
    const looksLikeJson = contentType.includes('application/json')
      || trimmed.startsWith('{')
      || trimmed.startsWith('[');

    if (looksLikeJson) {
      try {
        return JSON.parse(trimmed);
      } catch (error) {
        console.warn('Failed to parse JSON response body:', error);
      }
    }

    return trimmed;
  },

  // GET request
  async get(endpoint, options = {}) {
    return this.request(endpoint, {
      method: 'GET',
      ...options
    });
  },

  // POST request
  async post(endpoint, body) {
    return this.request(endpoint, {
      method: 'POST',
      body: JSON.stringify(body)
    });
  },

  // PATCH request
  async patch(endpoint, body) {
    return this.request(endpoint, {
      method: 'PATCH',
      body: JSON.stringify(body)
    });
  },

  // PUT request
  async put(endpoint, body) {
    return this.request(endpoint, {
      method: 'PUT',
      body: JSON.stringify(body)
    });
  },

  // DELETE request
  async delete(endpoint) {
    return this.request(endpoint, {
      method: 'DELETE'
    });
  }
};

const Loading = {
  overlay: null,
  activeCount: 0,

  ensureOverlay() {
    if (this.overlay) {
      return this.overlay;
    }

    const overlay = document.createElement('div');
    overlay.className = 'emr-loading-overlay hidden';
    overlay.innerHTML = `
      <div class="emr-loading-card" role="status" aria-live="polite">
        <div class="emr-loading-spinner" aria-hidden="true"></div>
        <div class="emr-loading-text">Đang tải dữ liệu...</div>
      </div>
    `;
    document.body.appendChild(overlay);
    this.overlay = overlay;
    return overlay;
  },

  show(message = 'Đang tải dữ liệu...') {
    const overlay = this.ensureOverlay();
    this.activeCount += 1;
    overlay.querySelector('.emr-loading-text').textContent = message;
    overlay.classList.remove('hidden');
    document.body.classList.add('emr-loading-active');
  },

  hide() {
    if (this.activeCount > 0) {
      this.activeCount -= 1;
    }

    if (this.activeCount === 0 && this.overlay) {
      this.overlay.classList.add('hidden');
      document.body.classList.remove('emr-loading-active');
    }
  },

  setButton(button, isBusy, busyText = 'Đang xử lý...') {
    if (!button) {
      return;
    }

    if (isBusy) {
      if (!button.dataset.originalHtml) {
        button.dataset.originalHtml = button.innerHTML;
      }

      button.disabled = true;
      button.classList.add('is-loading');
      button.innerHTML = `<span class="emr-btn-spinner" aria-hidden="true"></span>${busyText}`;
      return;
    }

    button.disabled = false;
    button.classList.remove('is-loading');
    if (button.dataset.originalHtml) {
      button.innerHTML = button.dataset.originalHtml;
      delete button.dataset.originalHtml;
    }
  },

  async run(task, options = {}) {
    const { message = 'Đang tải dữ liệu...', button = null, buttonText = 'Đang xử lý...' } = options;

    if (button) {
      this.setButton(button, true, buttonText);
    } else {
      this.show(message);
    }

    try {
      return await task();
    } finally {
      if (button) {
        this.setButton(button, false);
      } else {
        this.hide();
      }
    }
  }
};

// Toast notification system
const Toast = {
  container: null,

  init() {
    if (!this.container) {
      this.container = document.getElementById('toastContainer') || document.createElement('div');
      this.container.classList.add('toast-container');
      this.container.setAttribute('aria-live', 'assertive');
      this.container.setAttribute('aria-atomic', 'true');

      if (!this.container.id) {
        this.container.id = 'toastContainer';
        document.body.appendChild(this.container);
      }
    }
  },

  show(message, type = 'info', durationParam = 3000) {
    this.init();

    const prefersReducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    const duration = prefersReducedMotion ? 0 : durationParam;

    const toast = document.createElement('div');
    toast.className = `toast ${type}`;
    toast.setAttribute('role', 'alert');

    const icons = {
      success: '✓',
      error: '✕',
      warning: '⚠',
      info: 'ℹ'
    };

    const titles = {
      success: 'Success',
      error: 'Error',
      warning: 'Warning',
      info: 'Info'
    };

    toast.innerHTML = `
      <div class="toast-icon" aria-hidden="true">${icons[type]}</div>
      <div class="toast-content">
        <div class="toast-title">${titles[type]}</div>
        <div class="toast-message">${message}</div>
      </div>
    `;

    this.container.appendChild(toast);

    const dismissToast = () => {
      if (prefersReducedMotion) {
        toast.remove();
      } else {
        toast.style.animation = 'slideIn 0.3s ease-out reverse';
        setTimeout(() => {
          toast.remove();
        }, 300);
      }
    };

    if (duration > 0) {
      setTimeout(dismissToast, duration);
    }
  },

  success(message, duration) {
    this.show(message, 'success', duration);
  },

  error(message, duration) {
    this.show(message, 'error', duration);
  },

  warning(message, duration) {
    this.show(message, 'warning', duration);
  },

  info(message, duration) {
    this.show(message, 'info', duration);
  }
};

// Focus trap utility for modals
const FocusTrap = {
  activeElement: null,
  focusableSelectors: 'button, [href], input, select, textarea, [tabindex]:not([tabindex="-1"])',

  trap(modalElement) {
    this.activeElement = document.activeElement;
    const focusable = modalElement.querySelectorAll(this.focusableSelectors);
    const firstFocusable = focusable[0];
    const lastFocusable = focusable[focusable.length - 1];

    if (firstFocusable) {
      firstFocusable.focus();
    }

    const handleKeyDown = (e) => {
      if (e.key !== 'Tab') return;

      if (e.shiftKey) {
        if (document.activeElement === firstFocusable) {
          lastFocusable?.focus();
          e.preventDefault();
        }
      } else {
        if (document.activeElement === lastFocusable) {
          firstFocusable?.focus();
          e.preventDefault();
        }
      }
    };

    modalElement.addEventListener('keydown', handleKeyDown);
    modalElement._focusTrapHandler = handleKeyDown;
  },

  release(modalElement) {
    if (modalElement && modalElement._focusTrapHandler) {
      modalElement.removeEventListener('keydown', modalElement._focusTrapHandler);
      delete modalElement._focusTrapHandler;
    }
    if (this.activeElement) {
      this.activeElement.focus();
      this.activeElement = null;
    }
  }
};

// Modal utility
const Modal = {
  open(modalId) {
    const modal = document.getElementById(modalId);
    if (modal) {
      modal.classList.add('active');
      document.body.style.overflow = 'hidden';
      FocusTrap.trap(modal);
    }
  },

  close(modalId) {
    const modal = document.getElementById(modalId);
    if (modal) {
      modal.classList.remove('active');
      document.body.style.overflow = '';
      FocusTrap.release(modal);
    }
  },

  closeAll() {
    document.querySelectorAll('.modal-overlay.active').forEach(modal => {
      modal.classList.remove('active');
      FocusTrap.release(modal);
    });
    document.body.style.overflow = '';
  }
};

// Form validation helper
const FormValidator = {
  validate(formElement) {
    const errors = [];
    const inputs = formElement.querySelectorAll('[required]');

    // Clear previous errors
    formElement.querySelectorAll('.form-error').forEach(el => el.remove());

    inputs.forEach(input => {
      if (!input.value.trim()) {
        const fieldName = input.getAttribute('aria-label') || input.name || input.id;
        const errorMsg = `${fieldName} là bắt buộc`;
        errors.push(errorMsg);

        input.classList.add('error');
        input.setAttribute('aria-invalid', 'true');

        // Add error message with aria-live
        const errorDiv = document.createElement('div');
        errorDiv.className = 'form-error';
        errorDiv.setAttribute('role', 'alert');
        errorDiv.setAttribute('aria-live', 'polite');
        errorDiv.textContent = errorMsg;
        input.parentElement.appendChild(errorDiv);

        // Link error to input
        const errorId = `${input.id}-error`;
        errorDiv.id = errorId;
        input.setAttribute('aria-describedby', errorId);
      } else {
        input.classList.remove('error');
        input.removeAttribute('aria-invalid');
        input.removeAttribute('aria-describedby');
      }
    });

    return {
      isValid: errors.length === 0,
      errors
    };
  },

  clearErrors(formElement) {
    formElement.querySelectorAll('.error').forEach(el => {
      el.classList.remove('error');
      el.removeAttribute('aria-invalid');
      el.removeAttribute('aria-describedby');
    });
    formElement.querySelectorAll('.form-error').forEach(el => {
      el.remove();
    });
  }
};

// Confirmation dialog
function confirmAction(message) {
  return new Promise((resolve) => {
    // Create accessible confirmation modal
    const modalHtml = `
      <div class="modal-overlay active" id="confirmModal" role="dialog" aria-modal="true" aria-labelledby="confirmTitle">
        <div class="modal">
          <div class="modal-header">
            <h3 class="modal-title" id="confirmTitle">Xác nhận</h3>
          </div>
          <div class="modal-body">
            <p>${message}</p>
          </div>
          <div class="modal-footer">
            <button class="btn btn-secondary" id="confirmCancelBtn">Hủy</button>
            <button class="btn btn-primary" id="confirmOkBtn" autofocus>Xác nhận</button>
          </div>
        </div>
      </div>
    `;

    document.body.insertAdjacentHTML('beforeend', modalHtml);
    const modal = document.getElementById('confirmModal');
    document.body.style.overflow = 'hidden';
    FocusTrap.trap(modal);

    const resolveConfirm = (result) => {
      FocusTrap.release(modal);
      document.body.style.overflow = '';
      modal.remove();
      resolve(result);
    };

    document.getElementById('confirmOkBtn').onclick = () => resolveConfirm(true);
    document.getElementById('confirmCancelBtn').onclick = () => resolveConfirm(false);

    // Close on Escape
    const handleEscape = (e) => {
      if (e.key === 'Escape') {
        resolveConfirm(false);
        document.removeEventListener('keydown', handleEscape);
      }
    };
    document.addEventListener('keydown', handleEscape);
  });
}

// Format date helper
function formatDate(dateString) {
  if (!dateString) return 'N/A';
  const date = new Date(dateString);
  return date.toLocaleDateString('vi-VN', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit'
  });
}

// Format date only
function formatDateOnly(dateString) {
  if (!dateString) return 'N/A';
  const date = new Date(dateString);
  return date.toLocaleDateString('vi-VN', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit'
  });
}

function formatTime(dateString) {
    if (!dateString) return '--:--';
    const d = new Date(dateString);
    if (isNaN(d.getTime())) return '--:--';
    return d.getHours().toString().padStart(2, '0') + ':' + d.getMinutes().toString().padStart(2, '0');
}

// Debounce helper
function debounce(func, wait) {
  let timeout;
  return function executedFunction(...args) {
    const later = () => {
      clearTimeout(timeout);
      func(...args);
    };
    clearTimeout(timeout);
    timeout = setTimeout(later, wait);
  };
}

// Close modal on overlay click
document.addEventListener('click', (e) => {
  if (e.target.classList.contains('modal-overlay')) {
    Modal.closeAll();
  }
});

// Close modal on Escape key
document.addEventListener('keydown', (e) => {
  if (e.key === 'Escape') {
    Modal.closeAll();
  }
});
