import { useState } from 'react';
import type { Language } from '../language';
import { getLanguage, setLanguage, SUPPORTED_LANGUAGES } from '../language';

export function LanguageSwitcher()
{
    const [current, setCurrent] = useState<Language>(getLanguage);

    const handleSelect = (lang: Language) =>
    {
        setLanguage(lang);
        setCurrent(lang);
    };

    return (
        <div className="language-switcher">
            {SUPPORTED_LANGUAGES.map((lang) => (
                <button
                    key={lang}
                    type="button"
                    className={lang === current ? 'active' : undefined}
                    aria-pressed={lang === current}
                    onClick={() => handleSelect(lang)}
                >
                    {lang.toUpperCase()}
                </button>
            ))}
        </div>
    );
}
