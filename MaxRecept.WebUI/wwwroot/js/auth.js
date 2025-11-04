export async function login(email, password, rememberMe, returnUrl) {
    const fd = new FormData();
    fd.append('email', email);
    fd.append('password', password);
    if (rememberMe) fd.append('rememberMe', 'true');

    const resp = await fetch('/auth/login', {
        method: 'POST',
        body: fd,
        credentials: 'include'
    });

    if (!resp.ok) {
        return { ok: false, status: resp.status };
    }

    // full reload so new cookie/auth state is used
    window.location.href = returnUrl && returnUrl.length ? returnUrl : '/';
    return { ok: true };
}