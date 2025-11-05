//export async function login(email, password, rememberMe, returnUrl) {
//    const fd = new FormData();
//    fd.append('email', email);
//    fd.append('password', password);
//    if (rememberMe) fd.append('rememberMe', 'true');

//    const resp = await fetch('/auth/login', {
//        method: 'POST',
//        body: fd,
//        credentials: 'include'
//    });

//    if (!resp.ok) {
//        return { ok: false, status: resp.status };
//    }

//    // full reload so new cookie/auth state is used
//    window.location.href = returnUrl && returnUrl.length ? returnUrl : '/';
//    return { ok: true };
//}

export async function login(email, password, rememberMe) {
    // We must use FormData to send the values,
    // just like a real HTML form post.
    const formData = new FormData();
    formData.append('email', email);
    formData.append('password', password);
    formData.append('rememberMe', rememberMe);

    try {
        const response = await fetch('/auth/login', {
            method: 'POST',
            body: formData
            // Note: No 'Content-Type' header. The browser
            // sets it correctly for FormData (multipart/form-data).
        });

        // We just care if it was successful (200-299 status)
        // The browser will have automatically handled the 'Set-Cookie'
        // header from the response.
        return response.ok;

    } catch (error) {
        console.error('Login fetch failed:', error);
        return false;
    }
}