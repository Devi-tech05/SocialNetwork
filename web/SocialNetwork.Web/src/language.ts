// საიტის ენა; სერვერი მას Accept-Language header-იდან კითხულობს
export type Language = 'en' | 'ka';

export const SUPPORTED_LANGUAGES: Language[] = ['en', 'ka'];
export const DEFAULT_LANGUAGE: Language = 'en';

const storageKey = 'lang';

export function getLanguage(): Language
{
    const stored = localStorage.getItem(storageKey);
    return SUPPORTED_LANGUAGES.find((lang) => lang === stored) ?? DEFAULT_LANGUAGE;
}

export function setLanguage(lang: Language): void
{
    localStorage.setItem(storageKey, lang);
}
