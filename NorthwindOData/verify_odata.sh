#!/bin/bash

# Base URL
BASE_URL="http://localhost:5000/odata"

# Function to test an endpoint
test_endpoint() {
    URL="$BASE_URL/$1"
    echo "Testing: $URL"
    RESPONSE=$(curl -s -o /dev/null -w "%{http_code}" "$URL")
    if [ "$RESPONSE" == "200" ]; then
        echo "SUCCESS: $URL returned 200"
    else
        echo "FAILURE: $URL returned $RESPONSE"
        curl -s "$URL"
    fi
    echo "--------------------------------------------------"
}

# Function to test specific query options
test_query() {
    URL="$BASE_URL/$1"
    echo "Testing Query: $URL"
    RESPONSE=$(curl -s "$URL")
    # Check if the response contains the expected data or structure
    if [[ $RESPONSE == *"value"* ]] || [[ $RESPONSE == *"[{"* ]]; then
         echo "SUCCESS: Query returned data."
         echo "Snippet: ${RESPONSE:0:200}..."
    else
         echo "FAILURE: Query failed."
         echo "Response: $RESPONSE"
    fi
    echo "--------------------------------------------------"
}

echo "Starting OData Verification..."

# 1. Basic Entity Sets
test_endpoint "Products"
test_endpoint "Customers"
test_endpoint "Orders"

# 2. $select
test_query "Products?\$select=ProductName,UnitPrice"

# 3. $filter
# Encoded "UnitPrice gt 20"
test_query "Products?\$filter=UnitPrice%20gt%2020"

# 4. $orderby
# Encoded "UnitPrice desc"
test_query "Products?\$orderby=UnitPrice%20desc"

# 5. $expand
test_query "Products?\$expand=Category"

# 6. $count
test_query "Products?\$count=true"

# 7. $compute (OData v4 feature)
# Encoded "UnitPrice mul 1.1 as PriceWithTax"
# Note: we also select it to see it.
test_query "Products?\$compute=UnitPrice%20mul%201.1%20as%20PriceWithTax&\$select=ProductName,PriceWithTax"

# 8. $apply (Aggregation)
# Encoded "groupby((CategoryID),aggregate(UnitPrice with average as AveragePrice))"
test_query "Products?\$apply=groupby((CategoryID),aggregate(UnitPrice%20with%20average%20as%20AveragePrice))"

echo "Verification Complete."
