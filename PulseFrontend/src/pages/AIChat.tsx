import React, { useEffect, useRef, useState } from 'react';
import { Bot, Loader2, Send, Sparkles, User } from 'lucide-react';
import { apiClient } from '../api/axios';

interface ChatMessage {
  role: 'user' | 'ai';
  content: string;
  timestamp: Date;
}

interface ApiProblemDetails {
  title?: string;
  detail?: string;
}

export const AIChat: React.FC = () => {
  const [messages, setMessages] = useState<ChatMessage[]>([
    {
      role: 'ai',
      content: 'Привет! Я AI-ассистент Pulse. Могу помочь с товарами, складами, заказами и остатками. Что хотите узнать?',
      timestamp: new Date(),
    },
  ]);
  const [input, setInput] = useState('');
  const [loading, setLoading] = useState(false);
  const messagesEndRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  }, [messages]);

  const getErrorMessage = (err: unknown): string => {
    const axiosErr = err as {
      message?: string;
      response?: {
        status?: number;
        data?: ApiProblemDetails;
      };
    };

    if (axiosErr?.response?.status === 401) {
      return 'Сессия истекла. Пожалуйста, войдите заново.';
    }

    const detail = axiosErr?.response?.data?.detail?.trim();
    if (detail) {
      return detail;
    }

    if (axiosErr?.message?.toLowerCase().includes('network')) {
      return 'Не удалось связаться с backend. Проверьте, что API запущен и доступен.';
    }

    return 'Не удалось получить ответ от AI. Попробуйте снова.';
  };

  const sendMessage = async () => {
    if (!input.trim() || loading) return;

    const userMsg: ChatMessage = { role: 'user', content: input.trim(), timestamp: new Date() };
    setMessages(prev => [...prev, userMsg]);
    setInput('');
    setLoading(true);

    try {
      const historyPayload = messages.map(m => ({
        role: m.role === 'ai' ? 'assistant' : 'user',
        content: m.content,
      }));

      const res = await apiClient.post('/AI/chat', {
        message: userMsg.content,
        history: historyPayload,
      });

      const aiResponse = res.data?.data?.response || 'Не удалось получить ответ.';
      setMessages(prev => [...prev, { role: 'ai', content: aiResponse, timestamp: new Date() }]);
    } catch (err: unknown) {
      setMessages(prev => [
        ...prev,
        { role: 'ai', content: `Ошибка: ${getErrorMessage(err)}`, timestamp: new Date() },
      ]);
    } finally {
      setLoading(false);
    }
  };

  const handleKeyDown = (e: React.KeyboardEvent) => {
    if (e.key === 'Enter' && !e.shiftKey) {
      e.preventDefault();
      sendMessage();
    }
  };

  const quickQuestions = [
    'привет',
    'privet',
    'кто ты',
    'что есть на складе',
  ];

  return (
    <div className="main-content" style={{ display: 'flex', flexDirection: 'column', height: 'calc(100vh - 32px)', overflow: 'hidden' }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '16px', flexShrink: 0 }}>
        <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
          <div style={{ width: '40px', height: '40px', borderRadius: '12px', background: 'linear-gradient(135deg, #3b82f6, #8b5cf6)', display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
            <Sparkles size={22} color="white" />
          </div>
          <div>
            <h1 className="page-title" style={{ marginBottom: 0 }}>AI Помощник</h1>
            <p style={{ color: 'var(--text-secondary)', fontSize: '0.8rem', marginTop: '2px' }}>Задайте вопрос о товарах, складах или заказах</p>
          </div>
        </div>
        <div style={{ background: 'rgba(16, 185, 129, 0.15)', color: 'var(--success-color)', padding: '6px 14px', borderRadius: '20px', fontSize: '0.8rem', fontWeight: 500 }}>
          Онлайн
        </div>
      </div>

      {messages.length <= 1 && (
        <div style={{ display: 'flex', gap: '8px', flexWrap: 'wrap', marginBottom: '16px', flexShrink: 0 }}>
          {quickQuestions.map((q, i) => (
            <button
              key={i}
              onClick={() => { setInput(q); }}
              style={{
                background: 'rgba(59, 130, 246, 0.1)',
                border: '1px solid rgba(59, 130, 246, 0.3)',
                color: 'var(--accent-color)',
                padding: '8px 16px',
                borderRadius: '20px',
                cursor: 'pointer',
                fontSize: '0.85rem',
                transition: 'all 0.2s',
              }}
              onMouseEnter={e => e.currentTarget.style.background = 'rgba(59, 130, 246, 0.2)'}
              onMouseLeave={e => e.currentTarget.style.background = 'rgba(59, 130, 246, 0.1)'}
            >
              {q}
            </button>
          ))}
        </div>
      )}

      <div className="glass-panel" style={{ flex: 1, padding: '20px', overflowY: 'auto', display: 'flex', flexDirection: 'column', gap: '16px', marginBottom: '16px' }}>
        {messages.map((msg, i) => (
          <div key={i} style={{ display: 'flex', gap: '12px', alignItems: 'flex-start', flexDirection: msg.role === 'user' ? 'row-reverse' : 'row' }}>
            <div style={{
              width: '36px',
              height: '36px',
              borderRadius: '50%',
              flexShrink: 0,
              background: msg.role === 'ai' ? 'linear-gradient(135deg, #3b82f6, #8b5cf6)' : 'var(--accent-color)',
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
            }}>
              {msg.role === 'ai' ? <Bot size={18} color="white" /> : <User size={18} color="white" />}
            </div>
            <div style={{
              maxWidth: '75%',
              padding: '14px 18px',
              borderRadius: '16px',
              background: msg.role === 'user' ? 'rgba(59, 130, 246, 0.2)' : 'rgba(255,255,255,0.05)',
              border: `1px solid ${msg.role === 'user' ? 'rgba(59, 130, 246, 0.3)' : 'var(--glass-border)'}`,
              whiteSpace: 'pre-wrap',
              lineHeight: '1.6',
              fontSize: '0.95rem',
            }}>
              {msg.content}
              <div style={{ fontSize: '0.7rem', color: 'var(--text-secondary)', marginTop: '6px', textAlign: msg.role === 'user' ? 'right' : 'left' }}>
                {msg.timestamp.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}
              </div>
            </div>
          </div>
        ))}

        {loading && (
          <div style={{ display: 'flex', gap: '12px', alignItems: 'center' }}>
            <div style={{ width: '36px', height: '36px', borderRadius: '50%', background: 'linear-gradient(135deg, #3b82f6, #8b5cf6)', display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
              <Bot size={18} color="white" />
            </div>
            <div style={{ padding: '14px 18px', borderRadius: '16px', background: 'rgba(255,255,255,0.05)', border: '1px solid var(--glass-border)', display: 'flex', alignItems: 'center', gap: '8px', color: 'var(--text-secondary)' }}>
              <Loader2 size={16} style={{ animation: 'spin 1s linear infinite' }} />
              Думаю...
            </div>
          </div>
        )}

        <div ref={messagesEndRef} />
      </div>

      <div style={{ display: 'flex', gap: '12px', flexShrink: 0 }}>
        <input
          type="text"
          className="input-field"
          placeholder="Напишите ваш вопрос..."
          value={input}
          onChange={e => setInput(e.target.value)}
          onKeyDown={handleKeyDown}
          disabled={loading}
          style={{ flex: 1, padding: '14px 20px', fontSize: '1rem' }}
        />
        <button onClick={sendMessage} disabled={loading || !input.trim()} className="btn-primary" style={{ padding: '14px 24px', display: 'flex', alignItems: 'center', gap: '8px', opacity: loading || !input.trim() ? 0.5 : 1 }}>
          <Send size={18} />
        </button>
      </div>

      <style>{`@keyframes spin { 100% { transform: rotate(360deg); } }`}</style>
    </div>
  );
};

export default AIChat;
