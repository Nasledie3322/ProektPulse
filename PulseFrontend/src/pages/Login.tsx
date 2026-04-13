import React, { useState } from 'react';
import { useAuth } from '../context/AuthContext';
import { apiClient } from '../api/axios';
import { useNavigate } from 'react-router-dom';
import { Lock, Mail, Loader2, AlertCircle, User } from 'lucide-react';

export const Login: React.FC = () => {
  const [isRegister, setIsRegister] = useState(false);
  const [userName, setUserName] = useState('');
  const [password, setPassword] = useState('');
  const [email, setEmail] = useState('');
  const [fullName, setFullName] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  
  const { login } = useAuth();
  const navigate = useNavigate();

  const handleLogin = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError('');
    
    try {
      const response = await apiClient.post('/Auth/login', { userName, password });
      if (response.data && response.data.data) {
        const payload = response.data.data;
        const token = payload.token;
        const user = {
            id: payload.userId,
            userName: payload.userName,
            email: payload.userName,
            fullName: payload.userName,
            roles: payload.roles
        };
        login(token, user);
        navigate('/');
      }
    } catch (err: unknown) {
      console.error(err);
      const axiosErr = err as { response?: { status?: number } };
      if (axiosErr.response?.status === 401 || axiosErr.response?.status === 400 || axiosErr.response?.status === 404) {
          setError('Неверный логин или пароль');
      } else {
          setError('Ошибка сети. Проверьте что бэкенд (API) запущен!');
      }
    } finally {
      setLoading(false);
    }
  };

  const handleRegister = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError('');
    setSuccess('');
    
    try {
      await apiClient.post('/Auth/register', { userName, password, email, fullName: fullName || userName });
      setSuccess('Регистрация успешна! Теперь вы можете войти.');
      setIsRegister(false);
    } catch (err: unknown) {
      const axiosErr = err as { response?: { data?: { detail?: string; title?: string } } };
      const msg = axiosErr?.response?.data?.detail || axiosErr?.response?.data?.title || 'Ошибка регистрации';
      setError(msg);
    } finally {
      setLoading(false);
    }
  };

  const switchMode = () => {
    setIsRegister(!isRegister);
    setError('');
    setSuccess('');
  };

  return (
    <div style={{ display: 'flex', height: '100vh', alignItems: 'center', justifyContent: 'center' }}>
      <div className="glass-panel" style={{ padding: '48px', width: '100%', maxWidth: '420px', textAlign: 'center' }}>
        <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'center', gap: '12px', marginBottom: '8px' }}>
          <img src="/favicon.svg" alt="Pulse Logo" style={{ width: '40px', height: '40px' }} />
          <h1 className="page-title" style={{ marginBottom: 0, fontSize: '2rem', background: 'linear-gradient(90deg, #3b82f6, #10b981)', WebkitBackgroundClip: 'text', WebkitTextFillColor: 'transparent', lineHeight: 1.2 }}>
            Pulse
          </h1>
        </div>
        <p style={{ color: 'var(--text-secondary)', marginBottom: '32px' }}>
          {isRegister ? 'Создайте новый аккаунт' : 'Войдите в панель управления'}
        </p>
        
        {error && (
          <div style={{ display: 'flex', alignItems: 'center', gap: '8px', background: 'rgba(239, 68, 68, 0.1)', color: 'var(--danger-color)', padding: '12px', borderRadius: '8px', marginBottom: '16px', textAlign: 'left' }}>
            <AlertCircle size={18} style={{ flexShrink: 0 }} />
            <span style={{ fontSize: '0.85rem' }}>{error}</span>
          </div>
        )}

        {success && (
          <div style={{ display: 'flex', alignItems: 'center', gap: '8px', background: 'rgba(16, 185, 129, 0.1)', color: 'var(--success-color)', padding: '12px', borderRadius: '8px', marginBottom: '16px', textAlign: 'left' }}>
            <span style={{ fontSize: '0.85rem' }}>✅ {success}</span>
          </div>
        )}

        <form onSubmit={isRegister ? handleRegister : handleLogin} style={{ display: 'flex', flexDirection: 'column', gap: '14px' }}>
          <div style={{ position: 'relative' }}>
            <Mail size={18} style={{ position: 'absolute', left: '16px', top: '50%', transform: 'translateY(-50%)', color: 'var(--text-secondary)' }} />
            <input 
              required type="text" className="input-field" 
              placeholder="Логин" 
              value={userName}
              onChange={(e) => setUserName(e.target.value)}
              style={{ paddingLeft: '44px' }}
            />
          </div>

          {isRegister && (
            <>
              <div style={{ position: 'relative' }}>
                <User size={18} style={{ position: 'absolute', left: '16px', top: '50%', transform: 'translateY(-50%)', color: 'var(--text-secondary)' }} />
                <input 
                  type="text" className="input-field" 
                  placeholder="Полное имя (необязательно)" 
                  value={fullName}
                  onChange={(e) => setFullName(e.target.value)}
                  style={{ paddingLeft: '44px' }}
                />
              </div>
              <div style={{ position: 'relative' }}>
                <Mail size={18} style={{ position: 'absolute', left: '16px', top: '50%', transform: 'translateY(-50%)', color: 'var(--text-secondary)' }} />
                <input 
                  required type="email" className="input-field" 
                  placeholder="Email" 
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  style={{ paddingLeft: '44px' }}
                />
              </div>
            </>
          )}

          <div style={{ position: 'relative' }}>
            <Lock size={18} style={{ position: 'absolute', left: '16px', top: '50%', transform: 'translateY(-50%)', color: 'var(--text-secondary)' }} />
            <input 
              required type="password" className="input-field" 
              placeholder="Пароль" 
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              style={{ paddingLeft: '44px' }}
            />
          </div>

          <button type="submit" className="btn-primary" style={{ marginTop: '8px' }} disabled={loading}>
            {loading ? <Loader2 size={20} style={{ animation: 'spin 1s linear infinite' }} /> : (isRegister ? 'Зарегистрироваться' : 'Войти в систему')}
          </button>
        </form>

        <div style={{ marginTop: '24px', fontSize: '0.9rem', color: 'var(--text-secondary)' }}>
          {isRegister ? 'Уже есть аккаунт?' : 'Нет аккаунта?'}{' '}
          <span onClick={switchMode} style={{ color: 'var(--accent-color)', cursor: 'pointer', fontWeight: 600 }}>
            {isRegister ? 'Войти' : 'Зарегистрироваться'}
          </span>
        </div>
      </div>
      <style>{`@keyframes spin { 100% { transform: rotate(360deg); } }`}</style>
    </div>
  );
};
