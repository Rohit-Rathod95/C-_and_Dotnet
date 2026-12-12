const initializeStorefront = () => {
  const cards = Array.from(document.querySelectorAll('.product-card'));
  const filters = Array.from(document.querySelectorAll('.filter-chip'));
  const search = document.querySelector('#product-search');
  const resultsCount = document.querySelector('.results-count strong');
  const emptyState = document.querySelector('.empty-state');
  const cartButton = document.querySelector('.cart-button');
  const cartCount = document.querySelector('.cart-count');
  const cartPopover = document.querySelector('#cart-popover');
  const cartPopoverCount = document.querySelector('.cart-popover-count');
  const cartEmpty = document.querySelector('.cart-empty');
  const cartItems = document.querySelector('.cart-items');
  const cartClose = document.querySelector('.cart-close');
  let activeCategory = 'all';
  const bag = new Map();
  let itemCount = 0;

  const updateProducts = () => {
    const query = search.value.trim().toLocaleLowerCase();
    let visibleCount = 0;

    cards.forEach((card) => {
      const matchesCategory = activeCategory === 'all' || card.dataset.category === activeCategory;
      const searchableText = [
        card.dataset.name,
        card.dataset.description,
        card.dataset.categoryName
      ].join(' ').toLocaleLowerCase();
      const matchesSearch = searchableText.includes(query);
      const isVisible = matchesCategory && matchesSearch;
      card.hidden = !isVisible;
      if (isVisible) visibleCount += 1;
    });

    if (resultsCount) resultsCount.textContent = visibleCount;
    if (emptyState) emptyState.hidden = visibleCount !== 0;
  };

  filters.forEach((filter) => {
    filter.addEventListener('click', () => {
      activeCategory = filter.dataset.filter;
      filters.forEach((option) => {
        const isActive = option === filter;
        option.classList.toggle('is-active', isActive);
        option.setAttribute('aria-pressed', String(isActive));
      });
      updateProducts();
    });
  });

  if (search) search.addEventListener('input', updateProducts);

  const closeCart = () => {
    cartPopover.hidden = true;
    cartButton.setAttribute('aria-expanded', 'false');
  };

  cartButton.addEventListener('click', () => {
    const isOpen = cartButton.getAttribute('aria-expanded') === 'true';
    cartPopover.hidden = isOpen;
    cartButton.setAttribute('aria-expanded', String(!isOpen));
  });

  cartClose.addEventListener('click', closeCart);
  document.addEventListener('click', (event) => {
    if (!cartPopover.contains(event.target) && !cartButton.contains(event.target)) closeCart();
  });

  document.querySelectorAll('.quick-add').forEach((button) => {
    button.addEventListener('click', () => {
      if (button.disabled) return;

      const productId = button.dataset.productId;
      const productName = button.closest('.product-card').dataset.name;
      const currentItem = bag.get(productId);
      const quantity = currentItem ? currentItem.quantity + 1 : 1;
      bag.set(productId, { name: productName, quantity });
      itemCount += 1;
      cartCount.textContent = itemCount;
      cartButton.setAttribute('aria-label', `Shopping bag, ${itemCount} ${itemCount === 1 ? 'item' : 'items'}`);
      cartPopoverCount.textContent = `(${itemCount})`;
      cartEmpty.hidden = true;

      const listItem = Array.from(cartItems.children)
        .find((item) => item.dataset.cartProductId === productId);
      if (listItem) {
        listItem.querySelector('.cart-item-quantity').textContent = `× ${quantity}`;
      } else {
        const item = document.createElement('li');
        item.dataset.cartProductId = productId;
        const name = document.createElement('span');
        name.textContent = productName;
        const quantity = document.createElement('span');
        quantity.className = 'cart-item-quantity';
        quantity.textContent = `× ${bag.get(productId).quantity}`;
        item.append(name, quantity);
        cartItems.append(item);
      }

      cartCount.classList.add('bump');
      window.setTimeout(() => cartCount.classList.remove('bump'), 180);
      const label = button.querySelector('.quick-add-label');
      label.textContent = 'Added!';
      window.setTimeout(() => {
        label.textContent = 'Add to bag';
      }, 1100);
    });
  });

  document.querySelectorAll('.wishlist-button').forEach((button) => {
    button.addEventListener('click', () => {
      const isSaved = button.getAttribute('aria-pressed') === 'true';
      const productName = button.closest('.product-card').dataset.name;
      button.setAttribute('aria-pressed', String(!isSaved));
      button.setAttribute('aria-label', `${isSaved ? 'Add' : 'Remove'} ${productName} ${isSaved ? 'to' : 'from'} wishlist`);
    });
  });

  const newsletterForm = document.querySelector('.newsletter-form');
  if (newsletterForm) {
    newsletterForm.addEventListener('submit', (event) => {
      event.preventDefault();
      document.querySelector('.newsletter-success').hidden = false;
      event.currentTarget.reset();
    });
  }
};

if (document.readyState === 'loading') {
  document.addEventListener('DOMContentLoaded', initializeStorefront);
} else {
  initializeStorefront();
}
