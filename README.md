# Smart Shopping Assistant

## Overview
This project implements a touchless shopping system using TUIO (Tangible User Interface Objects) for interactive, marker-based navigation. The application provides a seamless experience for customers to browse product categories, view details, and add items to their cart without physical touch, ideal for hygienic or interactive retail environments.

## Scenario
The system operates on a multi-screen interface:
- **Initial Screen**: Users place their ID card (TUIO marker) to sign in as Admin or Customer.
- **Admin Screen**: Displays system status for administrators.
- **Customer Screen**: Allows browsing of product categories, viewing product details, and managing a shopping cart.

Customers can interact with physical markers to select categories and navigate through product lists by rotating the markers.

## TUIO Markers and Interactions

### Sign-In/Sign-Out
- **ID 0**: Admin account access
- **ID 1**: Customer account access
- **ID 11**: Sign out and return to initial screen

### Customer Interactions
- **ID 2**: Snacks category
- **ID 3**: Milk category
- **ID 4**: Fruit category
- **ID 5**: Coffee category
- **ID 6**: Add selected item to cart

### Gesture Controls
- **Rotation Right (clockwise)**: Navigate to the next product in the selected category
- **Rotation Left (counter-clockwise)**: Navigate to the previous product in the selected category

## Features
- Real-time TUIO marker detection and tracking
- Dynamic product browsing with image and text details
- Shopping cart management
- Gesture-based navigation for product lists
- Visual feedback for marker positions and interactions

## Requirements
- .NET Framework 4.8
- TUIO library
- Compatible TUIO tracking system (e.g., camera with fiducial markers)

## How to Run
1. Ensure TUIO server is running on port 3333.
2. Place the appropriate TUIO markers on the tracking surface.
3. Run the application to start the touchless shopping experience.

## Project Structure
- `TuioDemo.cs`: Main application logic and UI rendering
- `TUIO_LIB/`: TUIO library components
- Images: Product images (milk1.png, snak1.png, etc.)