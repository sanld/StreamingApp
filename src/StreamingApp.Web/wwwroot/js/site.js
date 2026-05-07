// CineStream - Client-side logic

$(document).ready(function () {
    // Auto-hide alerts after 5 seconds
    setTimeout(function () {
        $('.alert').fadeOut('slow');
    }, 5000);

    // Movie card hover effect log (optional)
    $('.movie-card').hover(
        function () {
            $(this).find('.movie-title').css('color', '#fff');
        },
        function () {
            $(this).find('.movie-title').css('color', '#d4af37');
        }
    );

    // Form validation enhancement
    $('form').submit(function () {
        if ($(this).valid && !$(this).valid()) {
            return false;
        }
        $(this).find('button[type="submit"]').attr('disabled', 'disabled').html('<i class="fas fa-spinner fa-spin"></i> Đang xử lý...');
    });
});
