# Sourced only inside verify-android.sh. Never print private key material.
set +x
if [[ ${REQUIRE_PINNED_SIGNER:-false} == true && -z ${TEST_KEYSTORE:-} ]]; then
    echo "Pinned test signing required. Refusing temporary signing." >&2
    exit 1
fi
if [[ -n ${TEST_KEYSTORE:-}${TEST_PASSWORD:-}${TEST_ALIAS:-}${TEST_SHA256:-} ]]; then
    : "${TEST_KEYSTORE:?missing test keystore}" "${TEST_PASSWORD:?missing password}" "${TEST_ALIAS:?missing alias}" "${TEST_SHA256:?missing public fingerprint}"
    [[ $TEST_SHA256 =~ ^[[:xdigit:]]{64}$ ]]
    (
        umask 077
        temp=$(mktemp -d)
        trap 'rm -rf "$temp"' EXIT
        printf '%s' "$TEST_KEYSTORE" | base64 -d > "$temp/test.p12"
        unset TEST_KEYSTORE
        "$tools/apksigner" sign --ks "$temp/test.p12" --ks-key-alias "$TEST_ALIAS" \
          --ks-pass env:TEST_PASSWORD --key-pass env:TEST_PASSWORD --out "$temp/test.apk" "$apk"
        cert=$("$tools/apksigner" verify --print-certs "$temp/test.apk" | awk '/certificate SHA-256 digest:/ {print tolower($NF)}')
        [[ $cert == "${TEST_SHA256,,}" ]] || { echo 'Unexpected test signer'; exit 1; }
        mv "$temp/test.apk" "$apk"
    )
    echo "Pinned test signing key verified" > signing.txt
else
    echo "Ephemeral debug signing key. Upgrading earlier builds may fail." | tee signing.txt
fi
unset TEST_KEYSTORE TEST_PASSWORD TEST_ALIAS TEST_SHA256
