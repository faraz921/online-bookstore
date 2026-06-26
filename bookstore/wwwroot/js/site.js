// ================= SEARCH FUNCTIONALITY =================
function searchBooks() {
    let searchTerm = document.getElementById('searchInput').value.toLowerCase();
    let bookCards = document.querySelectorAll('.book-card');

    bookCards.forEach(card => {
        let title = card.getAttribute('data-title')?.toLowerCase() || '';
        let author = card.getAttribute('data-author')?.toLowerCase() || '';
        let category = card.getAttribute('data-category')?.toLowerCase() || '';

        if (title.includes(searchTerm) || author.includes(searchTerm) || category.includes(searchTerm)) {
            card.style.display = 'block';
        } else {
            card.style.display = 'none';
        }
    });

    // Show no results message
    let visibleCards = document.querySelectorAll('.book-card[style="display: block"], .book-card:not([style])');
    let noResults = document.getElementById('noResults');
    if (visibleCards.length === 0 && noResults) {
        noResults.style.display = 'block';
    } else if (noResults) {
        noResults.style.display = 'none';
    }
}

// ================= RANDOM BOOK GENERATOR =================
async function getRandomBook() {
    const modal = new bootstrap.Modal(document.getElementById('randomBookModal'));
    const loadingDiv = document.getElementById('randomBookLoading');
    const resultDiv = document.getElementById('randomBookResult');

    loadingDiv.style.display = 'block';
    resultDiv.style.display = 'none';
    modal.show();

    try {
        const response = await fetch('/Home/GetRandomBook');
        const book = await response.json();

        if (book) {
            document.getElementById('randomBookTitle').innerHTML = `<i class="fas fa-book me-2"></i>${book.title}`;
            document.getElementById('randomBookImage').src = book.image || '/website/img/book-placeholder.jpg';
            document.getElementById('randomBookAuthor').innerHTML = `<i class="fas fa-user me-2"></i>${book.author || 'Unknown'}`;
            document.getElementById('randomBookCategory').innerHTML = `<i class="fas fa-tag me-2"></i>${book.category || 'General'}`;
            document.getElementById('randomBookPrice').innerHTML = `<i class="fas fa-dollar-sign me-2"></i>${book.price}`;
            document.getElementById('randomBookDesc').innerText = book.description || 'No description available.';
            document.getElementById('randomBookAddBtn').href = `/Home/AddToCart?id=${book.id}`;
        }
    } catch (error) {
        console.error('Error:', error);
        resultDiv.innerHTML = '<div class="alert alert-danger">Error loading random book. Please try again.</div>';
    }

    loadingDiv.style.display = 'none';
    resultDiv.style.display = 'block';
}

// ================= AI ASSISTANT =================
function askAI() {
    let query = document.getElementById('aiQuery').value;
    let responseDiv = document.getElementById('aiResponse');

    if (!query.trim()) {
        responseDiv.innerHTML = '<div class="alert alert-warning">Please ask something about books!</div>';
        return;
    }

    responseDiv.innerHTML = '<div class="text-center"><i class="fas fa-spinner fa-spin fa-2x"></i><br>Thinking...</div>';

    fetch('/Home/AIBookAssistant', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ query: query })
    })
        .then(response => response.json())
        .then(data => {
            if (data.response) {
                responseDiv.innerHTML = `<div class="alert alert-success"><i class="fas fa-robot me-2"></i>${data.response}</div>`;
            } else {
                responseDiv.innerHTML = '<div class="alert alert-danger">Sorry, I could not process your request.</div>';
            }
        })
        .catch(error => {
            responseDiv.innerHTML = '<div class="alert alert-danger">Error connecting to AI assistant.</div>';
        });
}

// ================= QR SCANNER =================
let html5QrCode;

function startQRScanner() {
    const scannerContainer = document.getElementById('qr-reader');
    if (scannerContainer) {
        html5QrCode = new Html5Qrcode("qr-reader");

        const qrCodeSuccessCallback = (decodedText, decodedResult) => {
            // Stop scanning
            html5QrCode.stop().catch(err => console.error(err));

            // Redirect to book details
            window.location.href = `/Home/ProductDetail?id=${decodedText}`;
        };

        const config = { fps: 10, qrbox: { width: 250, height: 250 } };

        html5QrCode.start({ facingMode: "environment" }, config, qrCodeSuccessCallback)
            .catch(err => {
                console.error("Unable to start scanning", err);
                document.getElementById('qrError').innerHTML = '<div class="alert alert-danger">Camera access denied or not supported.</div>';
            });
    }
}

function stopQRScanner() {
    if (html5QrCode) {
        html5QrCode.stop().catch(err => console.error(err));
    }
}

// ================= SURPRISE ME BUTTON =================
document.addEventListener('DOMContentLoaded', function () {
    const surpriseBtn = document.getElementById('surpriseMeBtn');
    if (surpriseBtn) {
        surpriseBtn.addEventListener('click', getRandomBook);
    }

    // Search input event
    const searchInput = document.getElementById('searchInput');
    if (searchInput) {
        searchInput.addEventListener('keyup', searchBooks);
    }
});