<script setup lang="ts">
</script>

<template>
  <div class="hero-section">
    <div class="overlay">
      <h1>Welcome to JustEat!</h1>
      <p>Discover the best restaurants in your area and enjoy delicious meals delivered to your door.</p>
      <NuxtLink to="/restaurants" class="cta-button">Explore Restaurants</NuxtLink>
    </div>
  </div>

  <section class="info-section">
    <div class="content">
      <h2>Why Choose Us?</h2>
      <p>At JustEat, we partner with top-rated restaurants to bring you a wide variety of cuisines, from your favorite fast food to gourmet dining.</p>
    </div>
    <div class="image-section">
      <img src="https://www.mundofranquicia.com/wp-content/uploads/2019/07/justeat.jpg" alt="Delicious food">
    </div>
  </section>

  <!-- Footer Section -->
  <footer class="footer-section">
    <div class="footer-container">
      <div class="footer-column">
        <h3>Contact Us</h3>
        <ul>
          <li>Email: info@justeat.com</li>
          <li>Phone: +1 800 123 4567</li>
          <li>Address: 123 Food Street, Gourmet City</li>
        </ul>
      </div>

      <div class="footer-column">
        <h3>Follow Us</h3>
        <ul>
          <li><a href="#">Facebook</a></li>
          <li><a href="#">Instagram</a></li>
          <li><a href="#">Twitter</a></li>
        </ul>
      </div>

      <div class="footer-column">
        <h3>Our Partners</h3>
        <ul>
          <li>UberEats</li>
          <li>Deliveroo</li>
          <li>Glovo</li>
        </ul>
      </div>
    </div>
    <div class="footer-bottom">
      <p>&copy; 2026 JustEat. All rights reserved.</p>
    </div>
  </footer>
</template>

<style scoped>
/* Hero section with background image */
.hero-section {
  position: relative;
  height: 80vh;
  border-radius: 10px;
  background-image: url('https://estaticos-cdn.prensaiberica.es/clip/9f24c208-6cfb-472d-8a40-5d2c52a7b9e5_source-aspect-ratio_default_0.jpg');
  background-size: cover;
  background-position: center;
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
}

.overlay {
  background: rgba(0, 0, 0, 0.78); /* Dark overlay for better text visibility */
  padding: 40px;
  text-align: center;
  border-radius: 10px;
}

.overlay h1 {
  font-size: 3.5rem;
  margin-bottom: 20px;
  color: #ff9600;
}

.overlay p {
  font-size: 1.5rem;
  margin-bottom: 30px;
}

.cta-button {
  padding: 15px 30px;
  background-color: #ff9600;
  color: white;
  border: none;
  border-radius: 5px;
  text-transform: uppercase;
  font-weight: bold;
  text-decoration: none;
  cursor: pointer;
  transition: background 0.3s ease;
}
.cta-button:hover {
  background-color: #e57c00;
}

.info-section {   /* Info section */
  display: flex;
  align-items: center;
  padding: 50px 200px;
  background-color: #ffffff;
}

.info-section h2 {
  font-size: 3rem;
  color: #ff9600;
  margin-bottom: 20px;
}

.info-section p {
  font-size: 1.3rem;
  color: #000000;
}

.content {
  max-width: 500px;
  margin-right: 30px;
  text-align: center;
}

.image-section img {
  max-width: 100%;
  border-radius: 10px;
  box-shadow: 0 4px 10px rgba(0, 0, 0, 0.82);
}

/* Footer section styling */
.footer-section {
  background-color: #333;
  color: white;
  padding: 40px 20px;
  display: flex;
  flex-direction: column;
  align-items: center;
}

.footer-container {
  display: flex;
  justify-content: space-between;
  width: 80%;
  max-width: 1200px;
}

.footer-column {
  flex: 1;
  padding: 0 20px;
}

.footer-column h3 {
  font-size: 1.5rem;
  margin-bottom: 20px;
  color: #ff9600;
}

.footer-column ul {
  list-style-type: none;
  padding: 0;
}

.footer-column ul li {
  margin-bottom: 10px;
}

.footer-column ul li a {
  color: white;
  text-decoration: none;
  transition: color 0.3s ease;
}

.footer-column ul li a:hover {
  color: #ff9600;
}

/* Footer bottom section */
.footer-bottom {
  margin-top: 20px;
  text-align: center;
  font-size: 1rem;
  border-top: 1px solid #444;
  padding-top: 10px;
  width: 100%;
}
</style>
