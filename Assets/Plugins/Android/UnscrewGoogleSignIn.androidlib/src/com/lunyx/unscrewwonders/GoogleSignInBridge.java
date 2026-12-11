package com.lunyx.unscrewwonders;

import android.app.Activity;
import android.content.MutableContextWrapper;
import android.os.CancellationSignal;
import androidx.credentials.Credential;
import androidx.credentials.CredentialManager;
import androidx.credentials.CredentialManagerCallback;
import androidx.credentials.CustomCredential;
import androidx.credentials.GetCredentialRequest;
import androidx.credentials.GetCredentialResponse;
import androidx.credentials.ClearCredentialStateRequest;
import androidx.credentials.exceptions.GetCredentialException;
import androidx.credentials.exceptions.GetCredentialCancellationException;
import androidx.credentials.exceptions.ClearCredentialException;
import com.google.android.libraries.identity.googleid.GetSignInWithGoogleOption;
import com.google.android.libraries.identity.googleid.GoogleIdTokenCredential;
import java.security.SecureRandom;
import android.util.Base64;

/** Android account selection only; Firebase verifies the returned ID token. No gameplay storage. */
public final class GoogleSignInBridge {
    public interface Listener { void onResult(String token, String error); }
    private static volatile CancellationSignal pending;
    private static volatile String pendingId;
    private GoogleSignInBridge() {}
    public static void begin(Activity activity, String clientId, String requestId, Listener listener) {
        activity.runOnUiThread(() -> {
            if (pending != null) { listener.onResult("", "busy"); return; }
            CancellationSignal signal = new CancellationSignal();
            pending = signal; pendingId = requestId;
            try {
                byte[] random = new byte[32]; new SecureRandom().nextBytes(random);
                String nonce = Base64.encodeToString(random, Base64.NO_WRAP | Base64.URL_SAFE | Base64.NO_PADDING);
                GetSignInWithGoogleOption option = new GetSignInWithGoogleOption.Builder(clientId).setNonce(nonce).build();
                GetCredentialRequest request = new GetCredentialRequest.Builder().addCredentialOption(option).build();
                CredentialManager.create(activity).getCredentialAsync(new MutableContextWrapper(activity), request, signal,
                    command -> activity.runOnUiThread(command), new CredentialManagerCallback<GetCredentialResponse, GetCredentialException>() {
                        @Override public void onResult(GetCredentialResponse response) {
                            if (!requestId.equals(pendingId)) return;
                            pending = null; pendingId = null;
                            try {
                                Credential credential = response.getCredential();
                                if (!(credential instanceof CustomCredential) || !GoogleIdTokenCredential.TYPE_GOOGLE_ID_TOKEN_CREDENTIAL.equals(credential.getType())) {
                                    listener.onResult("", "credential"); return;
                                }
                                String token = GoogleIdTokenCredential.createFrom(credential.getData()).getIdToken();
                                listener.onResult(token, "");
                            } catch (Exception ignored) { listener.onResult("", "credential"); }
                        }
                        @Override public void onError(GetCredentialException error) {
                            if (!requestId.equals(pendingId)) return;
                            pending = null; pendingId = null;
                            listener.onResult("", error instanceof GetCredentialCancellationException ? "cancelled" : "unavailable");
                        }
                    });
            } catch (Exception ignored) { pending = null; pendingId = null; listener.onResult("", "unavailable"); }
        });
    }
    public static void cancel(String requestId) {
        if (requestId.equals(pendingId) && pending != null) {
            CancellationSignal signal=pending;pending=null;pendingId=null;signal.cancel();
        }
    }
    public static void clear(Activity activity, Listener listener) {
        activity.runOnUiThread(() -> {
            try {
                CredentialManager.create(activity).clearCredentialStateAsync(new ClearCredentialStateRequest(), null,
                    command -> activity.runOnUiThread(command), new CredentialManagerCallback<Void, ClearCredentialException>() {
                        @Override public void onResult(Void result) { listener.onResult("", ""); }
                        @Override public void onError(ClearCredentialException error) { listener.onResult("", "unavailable"); }
                    });
            } catch (Exception ignored) { listener.onResult("", "unavailable"); }
        });
    }
}
