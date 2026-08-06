(function () {
    console.log("[Child] authenticate.js loaded");

    // If already authenticated in this session, skip the handshake entirely
    // Use a cookie (not sessionStorage) — cookies survive across page reloads reliably in iframes
    if (document.cookie.indexOf("child_auth_done=1") !== -1) {
        console.log("[Child] Already authenticated — skipping handshake");
        return;
    }

    var MAX_RETRIES = 10;
    var RETRY_INTERVAL_MS = 500;
    var retries = 0;
    var tokenReceived = false;

    // Send child_ready to parent with retry logic
    function sendChildReady() {
        if (window.parent === window) {
            console.log("[Child] Not in iframe — skipping child_ready");
            return;
        }

        console.log("[Child] Sending child_ready to parent (attempt " + (retries + 1) + ")");
        window.parent.postMessage({ type: "child_ready" }, "*");

        retries++;
        if (retries < MAX_RETRIES && !tokenReceived) {
            setTimeout(sendChildReady, RETRY_INTERVAL_MS);
        }
    }

    // Start sending child_ready immediately
    sendChildReady();

    // Listen for the access token from parent
    window.addEventListener("message", function (event) {
        if (!event.data) return;

        console.log("[Child] Received message:", event.data.type);

        if (event.data.type !== "access_token" || !event.data.token) {
            return;
        }

        tokenReceived = true;
        var token = event.data.token;
        console.log("[Child] Got access_token, calling /api/auth/login");

        var xhr = new XMLHttpRequest();
        xhr.open("POST", "/api/auth/login", true);
        xhr.setRequestHeader("Content-Type", "application/json");
        xhr.withCredentials = true;

        xhr.onreadystatechange = function () {
            if (xhr.readyState === 4) {
                console.log("[Child] Login response status:", xhr.status);
                console.log("[Child] Login response body:", xhr.responseText);

                if (xhr.status === 200) {
                    try {
                        var result = JSON.parse(xhr.responseText);
                        if (result.success) {
                            console.log("[Child] Login success, setting cookie and reloading page");
                            document.cookie = "child_auth_done=1; path=/; SameSite=None; Secure";
                            window.location.reload();
                        }
                    } catch (e) {
                        console.error("[Child] Failed to parse response:", e);
                    }
                } else {
                    console.error("[Child] Login failed with status:", xhr.status);
                }
            }
        };

        xhr.send(JSON.stringify({ accessToken: token }));
    });
})();
