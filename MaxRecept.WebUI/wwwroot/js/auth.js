export async function login(email, password, rememberMe) {
    const formData = new FormData();
    formData.append('email', email);
    formData.append('password', password);
    formData.append('rememberMe', rememberMe);

    try {
        const response = await fetch('/auth/login', {
            method: 'POST',
            body: formData
        });
        return response.ok;
    } catch (error) {
        console.error('Login fetch failed:', error);
        return false;
    }
}

export async function logout() {
    await fetch('/auth/logout', { method: 'POST' });
}